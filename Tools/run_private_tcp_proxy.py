"""Pass bytes unchanged through a loopback-only, disposable test connection.

SIGUSR1 drops this proxy's current connections; it never stops the real gate.
No packet contents, account values, credentials, or authentication are logged.
"""
import asyncio, json, os, signal
from pathlib import Path
import argparse

async def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--report',required=True,type=Path)
    parser.add_argument('--listen-port',type=int,default=19090)
    args=parser.parse_args()
    assert 19090 <= args.listen_port <= 19099
    assert not args.report.exists()
    state={'status':'starting','pid':os.getpid(),'listen_host':'127.0.0.1','listen_port':args.listen_port,'destination_host':'127.0.0.1','destination_port':9090,'connections_accepted':0,'active_pairs':0,'drop_requests':0,'dropped_pairs':0,'payload_logging':False}
    pairs=set();done=asyncio.Event();tasks=set()
    def save(): args.report.write_text(json.dumps(state,indent=2)+'\n')
    async def pipe(reader,writer):
        while True:
            data=await reader.read(65536)
            if not data:return
            writer.write(data);await writer.drain()
    async def connected(reader,writer):
        pair=None;relays=[]
        try:
            remote_reader,remote_writer=await asyncio.open_connection('127.0.0.1',9090)
            pair=(writer,remote_writer);pairs.add(pair);state['connections_accepted']+=1;state['active_pairs']=len(pairs);save()
            relays=[asyncio.ensure_future(pipe(reader,remote_writer)),asyncio.ensure_future(pipe(remote_reader,writer))]
            await asyncio.wait(relays,return_when=asyncio.FIRST_COMPLETED)
        except (OSError,ConnectionError):pass
        finally:
            for task in relays:task.cancel()
            if relays:await asyncio.gather(*relays,return_exceptions=True)
            writer.close()
            if pair:
                pair[1].close();pairs.discard(pair)
            state['active_pairs']=len(pairs);save()
    def accept(reader,writer):
        task=asyncio.ensure_future(connected(reader,writer));tasks.add(task);task.add_done_callback(tasks.discard)
    def drop():
        state['drop_requests']+=1;state['dropped_pairs']+=len(pairs)
        for a,b in list(pairs):a.close();b.close()
        save()
    loop=asyncio.get_event_loop();loop.add_signal_handler(signal.SIGUSR1,drop)
    loop.add_signal_handler(signal.SIGTERM,done.set);loop.add_signal_handler(signal.SIGINT,done.set)
    server=await asyncio.start_server(accept,'127.0.0.1',args.listen_port)
    state['status']='running';save()
    await done.wait();server.close();await server.wait_closed()
    for a,b in list(pairs):a.close();b.close()
    if tasks:await asyncio.gather(*list(tasks),return_exceptions=True)
    state['status']='stopped';save()

if __name__=='__main__':asyncio.run(main())
