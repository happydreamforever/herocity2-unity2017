using UnityEngine;
using System.Collections;
using Resource;
using System.Collections.Generic;

public class AudioManagerControl : MonoBehaviour
{
    static private AudioManagerControl mInstance;
    static public AudioManagerControl Instance
    {
        get
        {
            if (mInstance == null)
                mInstance = Object.FindObjectOfType(typeof(AudioManagerControl)) as AudioManagerControl;
            if (mInstance == null)
            {
                Object raw = Resources.Load("Music/AudioManager");
                GameObject music = GameObject.Instantiate(raw) as GameObject;
                mInstance = music.transform.GetComponent<AudioManagerControl>();
            }
            return mInstance;
        }
    }
    static AudioListener mListener;       //音乐管理器

    void Awake()
    {
        mInstance = this;
    }

    private Dictionary<AudioType, AudioClip> cachedAudios = new Dictionary<AudioType, AudioClip>();
    private float bgmVolume = 0.15f;
    private float effectVolume = 0.6f;
    private AudioSource bgm;
    private AudioSource effect;
    private AudioSource mHeroWalk;
    private int heroWalkRequest;
    private AudioSource mRoleChoose;

    void OnDestroy()
    {
        cachedAudios.Clear();
        cachedAudios = null;
        Resources.UnloadUnusedAssets();
        System.GC.Collect();
        mInstance = null;
    }

    private IEnumerator LoadAndPlayAudioClip(AudioInfo audio, float destoryTimes, int walkRequest)
    {
        if (this == null || (audio.Type == 4 && walkRequest != heroWalkRequest)) yield break;
        if (!cachedAudios.ContainsKey((AudioType)(audio.Id)))
        {
            WWW audioStream = new WWW(ResourceManager.GetParamFullPathAtMD5("Music", audio.FileName));
            yield return audioStream;
            AudioClip audioClip = audioStream.assetBundle.MainAsset() as AudioClip;
            audioStream.assetBundle.Unload(false);//拿到资源本体后立即释放到ab的内存镜像
            // A short walk can end before its first clip finishes loading.
            // Retain the decoded clip, but do not restart canceled footsteps.
            if (this == null) yield break;
            if (audio.Type == 4 && walkRequest != heroWalkRequest)
            {
                if (audioClip != null && !cachedAudios.ContainsKey((AudioType)audio.Id))
                    cachedAudios.Add((AudioType)audio.Id, audioClip);
                yield break;
            }
            if (audioClip != null)
            {
                if (audio.Type == 1)//背景音乐
                {
                    string bgmSwitch = PlayerPrefs.GetString("GameMusicOnOrOff");
                    Debug.Log("bgmSwitch = " + bgmSwitch);
                    if (string.IsNullOrEmpty(bgmSwitch) || bgmSwitch.Equals("On"))
                        bgm = Play(audioClip, audio.Volume, 1f, true);
                }
                else if (audio.Type == 2)
                {
                    string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                    if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                    {
                        effect = PlayOneShot(audioClip, audio.Volume, 1);
                        if (!cachedAudios.ContainsKey((AudioType)audio.Id))
                            cachedAudios.Add((AudioType)audio.Id, audioClip);
                    }
                }
                else if (audio.Type == 3)
                {
                    string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                    if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                    {
                        effect = Play(audioClip, audio.Volume, 1, destoryTimes);
                        if (!cachedAudios.ContainsKey((AudioType)audio.Id))
                            cachedAudios.Add((AudioType)audio.Id, audioClip);
                    }
                }
                else if (audio.Type == 4)
                {
                    string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                    if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                    {
                        effect = Play(audioClip, audio.Volume, 1);
                        if (!cachedAudios.ContainsKey((AudioType)audio.Id))
                            cachedAudios.Add((AudioType)audio.Id, audioClip);
                    }
                }
                else if (audio.Type == 5)
                {
                    string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                    if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                    {
                        mRoleChoose = PlayOneShotAndDestory(audioClip, audio.Volume, 1);
                        if (!cachedAudios.ContainsKey((AudioType)audio.Id))
                            cachedAudios.Add((AudioType)audio.Id, audioClip);
                    }
                }
            }
        }
        else
        {
            if (audio.Type == 2)
            {
                string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                {
                    effect = PlayOneShot(cachedAudios[(AudioType)audio.Id], audio.Volume, 1);
                    yield break;
                }
            }
            else if (audio.Type == 3)
            {
                string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                {
                    effect = Play(cachedAudios[(AudioType)audio.Id], audio.Volume, 1, destoryTimes);
                    yield break;
                }
            }
            else if (audio.Type == 4)
            {
                string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                {
                    effect = Play(cachedAudios[(AudioType)audio.Id], audio.Volume, 1);
                    yield break;
                }
            }
            else if (audio.Type == 5)
            {
                string effectSwitch = PlayerPrefs.GetString("MusicEffectOnOrOff");
                if (string.IsNullOrEmpty(effectSwitch) || effectSwitch.Equals("On"))
                {
                    mRoleChoose = PlayOneShotAndDestory(cachedAudios[(AudioType)audio.Id], audio.Volume, 1);
                    yield break;
                }
            }
        }
    }

    public void PlayAudio(AudioType audioType)
    {
        AudioInfo ai = AudioInfoCache.GetAudioInfoById((int)audioType);
        if (ai != null)
            CoroutineManager.StartCoroutine(LoadAndPlayAudioClip(ai, 0, ai.Type == 4 ? ++heroWalkRequest : heroWalkRequest));
    }

    public void PlayAudio(string audio, float destoryTimes)
    {
        AudioInfo ai = AudioInfoCache.GetAudioInfoByName(audio);
        if (ai != null)
            CoroutineManager.StartCoroutine(LoadAndPlayAudioClip(ai, destoryTimes, ai.Type == 4 ? ++heroWalkRequest : heroWalkRequest));
    }

    /// <summary>
    /// 播放音乐
    /// </summary>
    /// <param name="clip"></param>
    /// <param name="volume"></param>
    /// <param name="pitch"></param>
    /// <param name="isLoop"></param>
    /// <returns></returns>
    public AudioSource Play(AudioClip clip, float volume, float pitch)
    {
        if (Utility.GetPlayerPrefs("MusicEffectOnOrOff") == "Off")
            return null;
        if (clip != null && volume > 0.01f)
        {
            if (mListener == null)
            {
                mListener = GameObject.FindObjectOfType(typeof(AudioListener)) as AudioListener;

                if (mListener == null)
                {
                    Camera cam = Camera.main;
                    if (cam == null)
                        cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
                    if (cam != null)
                        mListener = cam.gameObject.AddComponent<AudioListener>();
                }
            }

            if (mListener != null)
            {
                if (mHeroWalk != null)
                {
                    mHeroWalk.Stop();
                    Destroy(mHeroWalk);
                }
                mHeroWalk = mListener.gameObject.AddComponent<AudioSource>();
                mHeroWalk.clip = clip;
                mHeroWalk.volume = 0.2f;
                mHeroWalk.pitch = pitch;
                mHeroWalk.loop = true;
                mHeroWalk.Play();
                return mHeroWalk;
            }
        }
        return null;
    }

    public void DestoryAudio()
    {
        ++heroWalkRequest;
        if (mHeroWalk != null) mHeroWalk.Stop();
        Destroy(mHeroWalk);
        mHeroWalk = null;
    }

    public AudioSource Play(AudioClip clip, float volume, float pitch, bool isLoop)
    {
        if (Utility.GetPlayerPrefs("GameMusicOnOrOff") == "Off")
            return null;
        if (clip != null && volume > 0.01f)
        {
            if (mListener == null)
            {
                mListener = GameObject.FindObjectOfType(typeof(AudioListener)) as AudioListener;

                if (mListener == null)
                {
                    Camera cam = Camera.main;
                    if (cam == null)
                        cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
                    if (cam != null)
                        mListener = cam.gameObject.AddComponent<AudioListener>();
                }
            }

            if (mListener != null)
            {
                AudioSource source = mListener.GetComponent<AudioSource>();
                source = mListener.gameObject.AddComponent<AudioSource>();
                source.clip = clip;
                source.volume = volume;
                source.pitch = pitch;
                source.loop = isLoop;
                source.Play();
                if (!isLoop)
                {
                    Destroy(source, clip.length);
                }
                return source;
            }
        }
        return null;
    }

    /// <summary>
    /// 删除背景音乐
    /// </summary>
    public void DestoryAudioOfBgm()
    {
        Destroy(bgm);
    }

    public AudioSource Play(AudioClip clip, float volume, float pitch, float destoryTimes)
    {
        if (Utility.GetPlayerPrefs("MusicEffectOnOrOff") == "Off")
            return null;
        if (clip != null && volume > 0.01f)
        {
            if (mListener == null)
            {
                mListener = GameObject.FindObjectOfType(typeof(AudioListener)) as AudioListener;

                if (mListener == null)
                {
                    Camera cam = Camera.main;
                    if (cam == null)
                        cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
                    if (cam != null)
                        mListener = cam.gameObject.AddComponent<AudioListener>();
                }
            }

            if (mListener != null)
            {
                AudioSource source = mListener.GetComponent<AudioSource>();
                source = mListener.gameObject.AddComponent<AudioSource>();
                source.clip = clip;
                source.volume = volume;
                source.pitch = pitch;
                source.loop = true;
                source.Play();
                Destroy(source, destoryTimes);
                return source;

            }
        }
        return null;
    }

    /// <summary>
    /// 只播放一次的音乐
    /// </summary>
    /// <param name="clip"></param>
    /// <param name="volume"></param>
    /// <param name="pitch"></param>
    /// <returns></returns>
    public AudioSource PlayOneShot(AudioClip clip, float volume, float pitch)
    {
        if (Utility.GetPlayerPrefs("MusicEffectOnOrOff") == "Off")
            return null;
        if (clip != null && volume > 0.01f)
        {
            if (mListener == null)
            {
                mListener = GameObject.FindObjectOfType(typeof(AudioListener)) as AudioListener;

                if (mListener == null)
                {
                    Camera cam = Camera.main;
                    if (cam == null)
                    {
                        cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
                    }
                    if (cam != null)
                    {
                        mListener = cam.gameObject.AddComponent<AudioListener>();
                    }
                }
            }

            if (mListener != null)
            {
                AudioSource source = mListener.GetComponent<AudioSource>();
                source = mListener.gameObject.AddComponent<AudioSource>();
                source.clip = clip;
                source.volume = volume;
                source.pitch = pitch;
                source.Play();
                Destroy(source, clip.length);
                return source;
            }
        }
        return null;
    }

    /// <summary>
    /// 只播放一次的音乐和不可以多次播放的音乐
    /// </summary>
    /// <param name="clip"></param>
    /// <param name="volume"></param>
    /// <param name="pitch"></param>
    /// <returns></returns>
    public AudioSource PlayOneShotAndDestory(AudioClip clip, float volume, float pitch)
    {
        if (Utility.GetPlayerPrefs("MusicEffectOnOrOff") == "Off")
            return null;
        if (clip != null && volume > 0.01f)
        {
            if (mListener == null)
            {
                mListener = GameObject.FindObjectOfType(typeof(AudioListener)) as AudioListener;

                if (mListener == null)
                {
                    Camera cam = Camera.main;
                    if (cam == null)
                    {
                        cam = GameObject.FindObjectOfType(typeof(Camera)) as Camera;
                    }
                    if (cam != null)
                    {
                        mListener = cam.gameObject.AddComponent<AudioListener>();
                    }
                }
            }

            if (mListener != null)
            {
                Destroy(mRoleChoose);
                mRoleChoose = mListener.GetComponent<AudioSource>();
                mRoleChoose = mListener.gameObject.AddComponent<AudioSource>();
                mRoleChoose.clip = clip;
                mRoleChoose.volume = volume;
                mRoleChoose.pitch = pitch;
                mRoleChoose.Play();
                Destroy(mRoleChoose, clip.length);
                return mRoleChoose;
            }
        }
        return null;
    }
}
public enum AudioType
{
    Login = 0,
    System = 1,
    CityOfHuman = 2,
    CityOfSpirit = 3,      //精灵主城
    CityOfGhost = 4,       //亡灵
    CityOfSavage = 5,      //野蛮人
    Field = 6,
    Fight = 7,
    Succeed = 8,           //成功
    Transmit = 9,          //传送
    Defense = 10,           //防御
    SkillOne = 11,          //技能1
    SkillTwo = 12,          //技能2
    SkillThree = 13,        //技能3
    SkillFour = 14,         //技能4
    NearAttack = 15,        //近战攻击
    FarAttack = 16,         //远战攻击
    LevelUp = 17,           //升级
    Attacked = 18,          //受击
    Transport = 19,         //传送
    OpenUI = 20,             //打开界面
    Button = 21,             //按钮
    Yinyue_renleisiwang = 22,
    Yinyue_wanglingsiwang = 23,
    Yinyue_emosiwang = 24,
    Yinyue_jinglingsiwang = 25,
    Yinyue_yemansiwang = 26,
    Yinyue_jinzhangongji = 27,
    Yinyue_yuanchenggongji = 28,
    Yinyue_baoxiang = 29,
    Yinyue_beibaozhengli = 30,
    Yinyue_bubing = 31,
    Yinyue_caidan = 32,
    Yinyue_daxingjineng = 33,
    Yinyue_fayoujian = 34,
    Yinyue_feixing = 35,
    Yinyue_hengsao = 36,
    Yinyue_herowalk = 37,
    Yinyue_jianyi = 38,
    Yinyue_jinzhan = 39,
    Yinyue_kuangshi = 40,
    Yinyue_longhou = 41,
    Yinyue_mofagongji = 42,
    Yinyue_mofajian = 43,
    Yinyue_mucai = 44,
    Yinyue_paihang = 45,
    Yinyue_qibing = 46,
    Yinyue_qiehuanzhongzu = 47,
    Yinyue_renwuwancheng = 48,
    Yinyue_shangcheng = 49,
    Yinyue_shengxing = 50,
    Yinyue_shouyoujian = 51,
    Yinyue_shuijing = 52,
    Yinyue_yeshou = 53,
    Yinyue_zengyi = 54,
    Yinyue_zhandoukaishi = 55,
    Yinyue_zhanlingjianzhu = 56,
    Yinyue_zhaohuan = 57,
    Yinyue_zhongji = 58,
    Yinyue_zhongxing = 59,
    Yinyue_zhuangbei = 60,
    Yinyue_zhuchengshengji = 61,
    Yinyue_ziyuan = 62,
    Yinyue_jinruyouxi = 63,
    Yinyue_jinbi = 64,
    Yinyue_zhandoushengli = 65,
    Yinyue_zhandoushibai = 66,
    Yinyue_yingxiongxuanze = 67,
    Yinyue_chucheng = 68,
    Yinyue_Daoju = 69,
    Yinyue_guanbi = 70,
    Yinyue_guankaxuanze = 71,
    Yinyue_huicheng = 72,
    Yinyue_jinruguanka = 73,
    Yinyue_jinruzhandou = 74,
    Yinyue_tongyong = 75,
    Yinyue_xuanzebudui = 76,
    Yinyue_zhanqianjiemian = 77,
    Yinyue_zhengshou = 78,
    Yinyue_zhuangbeibudui = 79,
    yinyue_huihe = 80,
    yinyue_huodejiangli = 81,
    yinyue_youling = 82,
    yinyue_guangquan = 83,
    yinyue_changqiangbing = 84,
    yinyue_zhenchabing = 85,
    yinyue_banrenma = 86,
    yinyue_gongji01 = 87,
    yinyue_gongji02 = 88,
    yinyue_yingxiongshengji = 89,
    yinyue_changqiang = 90,
    yinyue_dadao = 91,
    yinyue_mubang = 92,
    yinyue_shou = 93,
    yinyue_xiaodao = 94,
    yinyue_liaotiankuang = 95,
    Yinyue_xixueguiMove = 96,
    yinyue_bimeng = 97,
    yinyue_cisha = 98,
    yinyue_datianshi = 99,
    yinyue_duyanjuren = 100,
    yinyue_gulong = 101,
    yinyue_jinglinglong = 102,
    yinyue_kanji = 103,
    yinyue_luanzhan = 104,
    yinyue_lvlong = 105,
    yinyue_minglong = 106,
    yinyue_mofadun = 107,
    yinyue_pizhan = 108,
    yinyue_youlingqishi = 109,
    Peiyin_humannan = 110,
    Peiyin_humannv = 111,
    Peiyin_numannan = 112,
    Peiyin_numannv = 113,
    Peiyin_orcnan = 114,
    Peiyin_orcnv = 115,
    Peiyin_undeadnan = 116,
    Peiyin_undeadnv = 117,
    Yinyue_baopo = 118,
    Yinyue_baozha = 119,
    Yinyue_bingqiang = 120,
    Yinyue_chaidanzhuanjia = 121,
    Yinyue_dileixianjing = 122,
    Yinyue_liansuoshandian = 123,
    Yinyue_liuxinghuoyu = 124,
    Yinyue_mofajisu = 125,
    Yinyue_mofashenjian = 126,
    Yinyue_morishenpan = 127,
    Yinyue_nuanguang = 128,
    Yinyue_pohuaimianyi = 129,
    Yinyue_tishen = 130,
    Yinyue_yandongbinghuan = 131,
    Yinyue_yuansuwuxiao = 132,
    Yinyue_zhaohuanhuoyuansu = 133,
    Yinyue_zhaohuanfenghuang = 134,
    Yinyue_zluanshilici = 135,
    Yinyue_zuzhoumianyi = 136,
}

public class AudioInfo
{
    public AudioInfo()
    {
    }

    public AudioInfo(int id, string fileName, int type, float volume)
    {
        this.id = id;
        this.fileName = fileName;
        this.type = type;
        this.volume = volume;
    }

    private int id;//关联于AudioType

    public int Id
    {
        get { return id; }
        set { id = value; }
    }
    private string fileName;

    public string FileName
    {
        get { return fileName; }
        set { fileName = value; }
    }
    private int type;//背景 or 片段音效

    /// <summary>
    ///1 背景 or 2片段音效
    /// </summary>
    public int Type
    {
        get { return type; }
        set { type = value; }
    }

    private float volume;

    public float Volume
    {
        get
        {
            return volume;
        }
        set
        {
            volume = value;
        }
    }
}

public class AudioInfoCache
{
    private static Dictionary<int, AudioInfo> rawAudioInfos = new Dictionary<int, AudioInfo>();
    public static void AddAudioInfo(int id, AudioInfo audioInfo)
    {
        if (rawAudioInfos.ContainsKey(id))
        {
            rawAudioInfos[id] = audioInfo;
            return;
        }
        rawAudioInfos.Add(id, audioInfo);
    }

    public static AudioInfo GetAudioInfoById(int id)
    {
        if (rawAudioInfos.ContainsKey(id))
            return rawAudioInfos[id];
        else
            return null;
    }

    public static AudioInfo GetAudioInfoByName(string fileName)
    {
        foreach (AudioInfo audioInfo in rawAudioInfos.Values)
        {
            if (audioInfo.FileName.Equals(fileName))
                return audioInfo;
        }
        return null;
    }
}
