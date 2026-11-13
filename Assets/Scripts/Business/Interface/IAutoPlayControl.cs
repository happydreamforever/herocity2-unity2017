using System.Collections;

public interface IAutoPlayControl
{

    void GetAutoPlaySetting(Hashtable data);
    void OnGetNextMonsterPos(Hashtable data);
    void OnMonsterInScene(Hashtable data);
    void SetStopAutoPlay();
    void ShowSetting();
    void Start();
    void StartAutoCollect(int task_id, int collect_class_id);
    void StartAutoPlay(Hashtable data);
    void Stop();
    void StopAutoPlay(Hashtable _data);

    bool IsAutoPlaying { get; }
}
