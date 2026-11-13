using System;
using System.Runtime.InteropServices;
using UnityEngine;

public interface IMove
{
    void ChangeSpeed(object packet);
    void CheckOnTransport();
    float CurrentX();
    float CurrentY();
    int GetDestPosition(out float x, out float y);
    int GetFuturePosition(long time_offset, out float x, out float y);
    void Interrupt();
    bool IsMoveEnd();
    void ResumeMove(int pos_idx, object data);
    void SetAoiID(int aoi_id);
    void SetChildRenderer(bool onVehicle);
    void SetCurrentScene(int scene_ins_id);
    void SetPosition(float x, float y);
    void SimulateJump(Vector3 t);
    void StartJumpByClient(float dst_x, float dst_y, int cmd_id);
    void StartJumpByService(object packet);
    void StartKeyMove(Vector3 vec, int cmd_id);
    void StartMove(float[] arr, int cmd_id, MOVE_TYPE move_type);
    void StartMoveByServer(object packet);
    void StopMove(int cmd_id);
    void StopMoveByServer(float x, float y);
    void UpdateMove();
    void UpdateSimulate();

    float BaseSpeed { get; set; }

    bool IsJump { get; }

    bool IsSimulate { get; set; }
}

