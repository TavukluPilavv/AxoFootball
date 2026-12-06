using UnityEngine;
namespace AxoFootball {
 [RequireComponent(typeof(Collider))]
 public class FootballBoundaryTrigger : MonoBehaviour {
  [SerializeField] private FootballMatchRules matchRules;
  [SerializeField] private FootballMatchRules.RestartType restartType=FootballMatchRules.RestartType.ThrowIn;
  [SerializeField,Range(0,1)] private int awardedTeam;
  [SerializeField] private Transform restartSpot;
  private bool waitingForExit;
  private void Reset(){GetComponent<Collider>().isTrigger=true;}
  private void OnTriggerEnter(Collider other){
   if(waitingForExit||matchRules==null)return;
   FootballBall found=other.GetComponent<FootballBall>();
   if(found==null)found=other.GetComponentInParent<FootballBall>();
   if(found==null)return;
   Vector3 spot=restartSpot!=null?restartSpot.position:found.transform.position;
   matchRules.AwardRestart(restartType,awardedTeam,spot);waitingForExit=true;
  }
  private void OnTriggerExit(Collider other){
   FootballBall found=other.GetComponent<FootballBall>();
   if(found==null)found=other.GetComponentInParent<FootballBall>();
   if(found!=null)waitingForExit=false;
  }
 }
}