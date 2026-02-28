using UnityEngine;

public class InputHandler : MonoBehaviour
{
    private ICommand NormalShoot;
    private ICommand UltiShoot;
    private ICommand Movement;
    [SerializeField] Player player;
    [SerializeField] float shootDelay;
    float currShootD;
    [SerializeField] float ultiDelay;
    float currUltiD;

    void Start() {
        NormalShoot = new Commands.NormalShootCommand(player);
        UltiShoot = new Commands.UltiShootCommand(player);
        Movement = new Commands.MoveCommand(player);
    }


    // Update is called once per frame
    void Update() {
        if (currShootD < shootDelay) currShootD += Time.deltaTime;
        if (currUltiD < ultiDelay) currUltiD += Time.deltaTime;
        Movement.Execute();

        if (Input.GetKey(KeyCode.Mouse0) && (currShootD >= shootDelay)) { 
            NormalShoot.Execute();
            currShootD = 0;
        }

        if (Input.GetKeyDown(KeyCode.E) && (currUltiD >= ultiDelay)) { 
            UltiShoot.Execute(); 
            currUltiD = 0;
        }
    }
}
