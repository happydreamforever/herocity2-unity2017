public class ArmyJoinResp : MessageBody
{
    private int eventId;

    public override void setSequnce(ProtocolSequence ps)
    {
        ps.add("eventId");
    }

    public int getEventId()
    {
        return eventId;
    }

    public void setEventId(int eventId)
    {
        this.eventId = eventId;
    }

}
