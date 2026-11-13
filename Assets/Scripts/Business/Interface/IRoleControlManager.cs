using System.Collections;

public interface IRoleControlManager {
    void SetMainRoleData(MessageBody data);
    ActorControl AddObj(MessageBody data);
    void CreateRole(MessageBody objData);
}
