"""Translate extracted Chinese game text locally with a reviewed glossary/post-edit step.

Use /home/dev/tools/coh-english-translation/venv/bin/python. The official Argos
zh_en 1.9 model runs locally. Full sentences are translated first; formatting
and numbers are checked, with protected-piece fallback when necessary. This
helper does not certify editorial accuracy or send source strings to a service.
"""
import argparse
from collections import Counter
import json
from pathlib import Path
import re

CJK = re.compile(r'[\u3400-\u9fff]')
PROTECTED = re.compile(r'(\{[^{}\r\n]+\}|\[[0-9a-fA-F]{6,8}\]|\[-\]|<[^<>\r\n]+>|\\[nrt]|\r\n|\r|\n|%[0-9.$+\-]*[dfsouxX])')
NUMBER = re.compile(r'(\d+(?:\.\d+)?)')
DEFAULT_MODEL = Path('/home/dev/tools/coh-english-translation/models/translate-zh_en-1_9')
FALLBACK_TERMS = {'第':'No.', '名':'Rank', '关':'Stage', '个':'', '场':'Battle', '层':'Floor', '点':'points', '级':'Level', '阶':'Tier', '天':'days', '小时':'hours', '分钟':'minutes', '秒':'seconds'}


def valid(source, target):
    return Counter(PROTECTED.findall(source)) == Counter(PROTECTED.findall(target)) and not (Counter(NUMBER.findall(source)) - Counter(NUMBER.findall(target)))


def join_pieces(pieces):
    result = ''
    for replacement in pieces:
        if not replacement:
            continue
        if result and ((result[-1].isalnum() and (replacement[0].isalnum() or replacement[0] == '{')) or (result[-1] == '}' and replacement[0].isalnum())):
            result += ' '
        result += replacement
    return result


class OfflineTranslator:
    def __init__(self, model=DEFAULT_MODEL, threads=2):
        import ctranslate2
        import sentencepiece
        self.tokenizer = sentencepiece.SentencePieceProcessor(model_file=str(model / 'sentencepiece.model'))
        self.translator = ctranslate2.Translator(str(model / 'model'), device='cpu', compute_type='int8', inter_threads=1, intra_threads=threads)
        self.cache = {}
        self.romanized = []
        self.protected_fallbacks = []

    def _raw_many(self, sources):
        pending = sorted({s for s in sources if CJK.search(s)} - self.cache.keys())
        for offset in range(0, len(pending), 48):
            batch = pending[offset:offset + 48]
            tokens = [self.tokenizer.encode(s, out_type=str) for s in batch]
            output = self.translator.translate_batch(tokens, beam_size=4, max_batch_size=48, max_input_length=1024, max_decoding_length=1024)
            for source, row in zip(batch, output):
                target = self.tokenizer.decode(row.hypotheses[0]).replace('\u2581', ' ').strip()
                target = re.sub(r'(?<=\d),(?=\d{3}\b)', '', target)
                if CJK.search(target):
                    from pypinyin import lazy_pinyin
                    self.romanized.append(source)
                    target = re.sub(r'[\u3400-\u9fff]+', lambda m: ' '.join(x.title() for x in lazy_pinyin(m.group())), target)
                if not target:
                    raise ValueError('Offline model returned empty translation')
                self.cache[source] = target

    def translate_many(self, texts):
        self._raw_many(texts)
        failed = [s for s in texts if CJK.search(s) and not valid(s, self.cache[s])]
        self._raw_many([p for s in failed for p in PROTECTED.split(s) if p and not PROTECTED.fullmatch(p)])
        numeric_failed = [p for s in failed for p in PROTECTED.split(s) if p and CJK.search(p) and not PROTECTED.fullmatch(p) and not valid(p, self.cache[p])]
        self._raw_many([p for s in numeric_failed for p in NUMBER.split(s) if p and not NUMBER.fullmatch(p)])
        output = []
        for source in texts:
            if not CJK.search(source):
                output.append(source)
                continue
            target = self.cache[source]
            if not valid(source, target):
                self.protected_fallbacks.append(source)
                pieces = []
                for p in PROTECTED.split(source):
                    if not p:
                        continue
                    if PROTECTED.fullmatch(p) or not CJK.search(p):
                        pieces.append(p)
                    elif valid(p, self.cache[p]):
                        pieces.append(self.cache[p])
                    else:
                        pieces.append(join_pieces([q if NUMBER.fullmatch(q) or not CJK.search(q) else FALLBACK_TERMS.get(q, self.cache[q]) for q in NUMBER.split(p) if q]))
                target = join_pieces(pieces)
            if not valid(source, target):
                raise ValueError('Translation changed protected formatting or numeric tokens')
            output.append(target)
        return output


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--input', required=True, type=Path, help='JSON array or object keyed by source strings')
    p.add_argument('--output', required=True, type=Path)
    p.add_argument('--model', type=Path, default=DEFAULT_MODEL)
    p.add_argument('--threads', type=int, default=2)
    args = p.parse_args()
    sources = list(json.loads(args.input.read_text()))
    results = json.loads(args.output.read_text()) if args.output.exists() else {}
    translator = OfflineTranslator(args.model, args.threads)
    pending = [s for s in sources if s not in results]
    for offset in range(0, len(pending), 100):
        batch = pending[offset:offset + 100]
        results.update(zip(batch, translator.translate_many(batch)))
        args.output.parent.mkdir(parents=True, exist_ok=True)
        temp = args.output.with_suffix(args.output.suffix + '.tmp')
        temp.write_text(json.dumps(results, ensure_ascii=False, indent=2) + '\n')
        temp.replace(args.output)
        print(json.dumps({'complete': len(results), 'total': len(sources), 'romanization_fallbacks': len(translator.romanized), 'protected_fallbacks': len(translator.protected_fallbacks)}), flush=True)
    assert not any(CJK.search(results[s]) for s in sources)


if __name__ == '__main__':
    main()
