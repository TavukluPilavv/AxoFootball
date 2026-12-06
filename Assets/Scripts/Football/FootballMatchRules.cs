using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace AxoFootball {
 public class FootballMatchRules : MonoBehaviour {
  public enum RestartType { ThrowIn, Corner, GoalKick, FreeKick }
  [SerializeField] private FootballBall ball;
  [SerializeField] private Text refereeMessageText, cardMessageText;
  [SerializeField] private AudioSource audioSource;
  [SerializeField] private AudioClip whistleClip;
  [SerializeField] private float restartBallLift=0.12f, messageDuration=3f;
  private readonly Dictionary<FootballPlayerController,int> yellowCards=new Dictionary<FootballPlayerController,int>();
  public void AwardRestart(RestartType type,int awardedTeam,Vector3 position) {
   if(ball==null || awardedTeam<0 || awardedTeam>1)return;
   Rigidbody body=ball.Body; body.velocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.position=position+Vector3.up*restartBallLift;
   string team=awardedTeam==0?"Ev sahibi":"Deplasman";
   string name=type==RestartType.ThrowIn?"Taç":type==RestartType.Corner?"Korner":type==RestartType.GoalKick?"Aut":"Frikik";
   ShowMessage(team+" - "+name); PlayWhistle();
  }
  public void RegisterFoul(FootballPlayerController offender,bool directRed) {
   if(offender==null || offender.IsSentOff)return;
   if(directRed){offender.SetSentOff(true);ShowCard("Kırmızı kart!");PlayWhistle();return;}
   int count; yellowCards.TryGetValue(offender,out count); count++; yellowCards[offender]=count;
   if(count>=2){offender.SetSentOff(true);ShowCard("İkinci sarı kart - kırmızı kart!");}
   else ShowCard("Sarı kart!");
   PlayWhistle();
  }
  public int GetYellowCardCount(FootballPlayerController player){int count;return player!=null&&yellowCards.TryGetValue(player,out count)?count:0;}
  private void ShowCard(string message){if(cardMessageText!=null)cardMessageText.text=message;ShowMessage(message);}
  private void ShowMessage(string message){if(refereeMessageText==null)return;refereeMessageText.text=message;CancelInvoke(nameof(ClearMessage));Invoke(nameof(ClearMessage),messageDuration);}
  private void ClearMessage(){if(refereeMessageText!=null)refereeMessageText.text=string.Empty;}
  private void PlayWhistle(){if(audioSource!=null&&whistleClip!=null)audioSource.PlayOneShot(whistleClip);}
 }
}