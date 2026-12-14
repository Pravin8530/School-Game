using UnityEngine;
using UnityEngine.AI;

public class ChaseState : ITeacherState
{
    private TeacherController teacher;
    private NavMeshAgent agent;
    private float timer = 0f;
    private float delay = 0f;
    private bool isDoneWaiting = false;
 private bool hasSetSearchTarget =false;
    public ChaseState(TeacherController teacher)
    {
        this.teacher = teacher;
        agent = teacher.GetComponent<NavMeshAgent>();
    }

    public void Enter()
    { 
        agent.speed = teacher.chaseSpeed;
        if (teacher.CurrentState is VadaPawState) return;


        teacher.teacherAnimation.PlayAnimation(teacher.teacherAnimation.supriseClip, 0.15f);
        agent.isStopped = true;
        timer = 0f;
        isDoneWaiting = false;
        hasSetSearchTarget = false;

        if (Time.time - teacher.lastSeenTimer < teacher.memoryTime)
        {
            delay = teacher.quickNoticeTime; // 0.2 seconds
        }
        else
        {
            delay = teacher.firstNoticeTime; // 2.0 seconds
        }
        teacher.lastSeenTimer = Time.time;
    }


    public void Update()
    { 

        if (!isDoneWaiting)
        {
            timer += Time.deltaTime;
            if (timer >= delay)
            {
                isDoneWaiting = true;
                agent.isStopped = false;

                teacher.teacherAnimation.PlayAnimation(teacher.teacherAnimation.chaseClip, 0.15f);
                AddressablesAudioManager.Instance.PlaySfx("Gasp");

                AddressablesAudioManager.Instance.PlayMusic("Chase");

            }
            return;
        }

        float distanceToPlayer = Vector3.Distance(teacher.transform.position, teacher.player.transform.position);
        if (distanceToPlayer <= 2.5f)
        {    AddressablesAudioManager.Instance.PlaySfx("KidScreem");
             teacher.ChangeState(new CatchState(teacher));
            return;
        }

        if (teacher.CanSeePlayer())
        {
            teacher.lastSeenTimer = Time.time;
            teacher.lastKnownPosition = teacher.player.transform.position;
            agent.SetDestination(teacher.player.transform.position);
        }
//         else
//         {

//             if (agent.destination != teacher.lastKnownPosition)
//             {
//                 agent.SetDestination(teacher.lastKnownPosition);
//                 NavMeshPath debugPath = new NavMeshPath();
//                 bool found = agent.CalculatePath(teacher.lastKnownPosition, debugPath);

//                 Debug.Log($"Target: {teacher.lastKnownPosition} | Found: {found} | Status: {debugPath.status}");
//                 Debug.Log(
//                            $"Path: {agent.pathStatus} | " +
//                           $"HasPath: {agent.hasPath} | " +
//                           $"Remaining: {agent.remainingDistance} | " +
//                          $"Velocity: {agent.velocity.magnitude}"
// );

//                 AddressablesAudioManager.Instance.FadeMusic(3f);
//             }
//             if (!agent.pathPending  && agent.remainingDistance <= agent.stoppingDistance )
//             {
//                 teacher.ChangeState(new SearchState(teacher));
             
//             }
//         }

else
{
    if (!hasSetSearchTarget)
    {
        Vector3 targetPos = teacher.lastKnownPosition;
        if (NavMesh.SamplePosition(teacher.lastKnownPosition, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            targetPos = hit.position;
        }

        agent.SetDestination(targetPos);
        hasSetSearchTarget = true;
        AddressablesAudioManager.Instance.FadeMusic(3f);
    }

    if (!agent.pathPending && agent.hasPath && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.5f))
    {
        teacher.ChangeState(new SearchState(teacher));
    }
}

    }

    public void Exit()
    {
        agent.isStopped = false;
    }

}