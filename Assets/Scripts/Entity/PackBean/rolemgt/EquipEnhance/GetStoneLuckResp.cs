public class GetStoneLuckResp : MessageBody{
	private string stoneLuck; //id:num;;

	public override void setSequnce(ProtocolSequence ps){
		ps.addString("stoneLuck","flashCode");
	}

	public string getStoneLuck(){
		return stoneLuck;
	}

	public void setStoneLuck(string stoneLuck){
		this.stoneLuck = stoneLuck;
	}

}