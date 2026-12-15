using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public interface ICommand {
    public void Run();
}

public class MoveCommand : ICommand
{
    public Rigidbody rb;
    public Vector3 force;
    private bool test;

    public MoveCommand(Rigidbody rb, Vector3 force)
    {
        this.rb = rb;
        this.force = force;
    }

    public MoveCommand()
    {
        test = true;
    }

    public void Run()
    {
        if (test) return;
        rb.AddForce(force, ForceMode.Force);
    }
}

public class FireCommand : ICommand
{
    public WeaponController weaponController;
    private bool test;

    public FireCommand(WeaponController weaponController)
    {
        this.weaponController = weaponController;
    }

    public FireCommand()
    {
        test = true;
    }

    public void Run()
    {
        if (test) return;
        if (weaponController)
            weaponController.Shoot();
    }
}

public class PauseCommand : ICommand
{
    public RunState runState;
    private bool test;

    public PauseCommand(RunState runState)
    {
        this.runState = runState;
    }

    public PauseCommand()
    {
        test = true;
    }

    public void Run()
    {
        if (test) return;
        if (runState.gameState == GameState.Paused)
        {
            runState.ChangeGameState(GameState.Run);
            Time.timeScale = 1;
        }
        else
        {
            runState.ChangeGameState(GameState.Paused);
            Time.timeScale = 0;
        }
    }
}

public class RetryCommand : ICommand
{
    private bool test;

    public RetryCommand(bool test = false)
    {
        this.test = test;
    }

    public void Run()
    {
        if (test) return;
        SceneManager.LoadScene("Arena");
    }
}

public class RotateCommand : ICommand
{
    public Transform targetTransform;
    public Transform cam;
    private bool test;

    public RotateCommand(Transform targetTransform, Transform cam)
    {
        this.targetTransform = targetTransform;
        this.cam = cam;
    }

    public RotateCommand()
    {
        test = true;
    }

    public void Run()
    {
        if (test) return;
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, 100))
        {
            hit.point = new Vector3(hit.point.x, targetTransform.position.y, hit.point.z);
            targetTransform.LookAt(Camera.main.ScreenToWorldPoint(new Vector3(Mouse.current.position.ReadValue().x, Mouse.current.position.ReadValue().y, Vector3.Distance(cam.position, hit.point))));
            targetTransform.rotation = Quaternion.Euler(0, targetTransform.eulerAngles.y, targetTransform.eulerAngles.z);
        }
    }
}