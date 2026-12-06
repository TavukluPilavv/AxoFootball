using UnityEngine;
using UnityEngine.UI;
namespace AxoFootball {
 public class FootballTouchControls : MonoBehaviour {
  [SerializeField] private FootballPlayerController player;
  [Header("Kick power UI")] [SerializeField] private Image kickPowerFill;
  [SerializeField] private float joystickDoubleTapWindow=0.32f,joystickTapThreshold=0.2f;
  private float lastJoystickTapTime=-10f; private bool joystickWasPressed;
  private void Awake(){if(player!=null)player.SetKeyboardInputEnabled(false);SetPowerBar(0f);}
  private void Update(){if(kickPowerFill!=null&&player!=null)SetPowerBar(player.KickCharge01);}
  public void Move(Vector2 direction){
   if(player==null)return;bool pressed=direction.sqrMagnitude>=joystickTapThreshold*joystickTapThreshold;
   if(pressed&&!joystickWasPressed){float now=Time.unscaledTime;if(now-lastJoystickTapTime<=joystickDoubleTapWindow){player.CancelKickCharge();SetPowerBar(0f);lastJoystickTapTime=-10f;}else lastJoystickTapTime=now;}
   joystickWasPressed=pressed;player.SetMoveInput(direction);
  }
  public void StopMoving(){joystickWasPressed=false;if(player!=null)player.SetMoveInput(Vector2.zero);}
  public void SprintPressed(){if(player!=null)player.SetSprint(true);} public void SprintReleased(){if(player!=null)player.SetSprint(false);}
  public void BeginGroundPass()=>BeginCharge(FootballPlayerController.KickType.GroundPass);
  public void BeginLoftedPass()=>BeginCharge(FootballPlayerController.KickType.LoftedPass);
  public void BeginThroughPass()=>BeginCharge(FootballPlayerController.KickType.ThroughPass);
  public void BeginShot()=>BeginCharge(FootballPlayerController.KickType.Shot);
  public void ReleaseKick(){if(player!=null)player.ReleaseKickCharge();SetPowerBar(0f);}
  public void CancelKick(){if(player!=null)player.CancelKickCharge();SetPowerBar(0f);}
  public void GroundPass(){if(player!=null)player.Pass(false);} public void LoftedPass(){if(player!=null)player.Pass(true);}
  public void ThroughPass(){if(player!=null)player.ThroughPass();} public void Shoot(){if(player!=null)player.Shoot();}
  public void ToggleCloseControl(){if(player!=null)player.ToggleCloseControl();}
  private void BeginCharge(FootballPlayerController.KickType type){if(player!=null)player.BeginKickCharge(type);}
  private void SetPowerBar(float value){if(kickPowerFill!=null)kickPowerFill.fillAmount=Mathf.Clamp01(value);}
 }}