using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using System.Collections;

public class FuseNew : MonoBehaviour
{
    public FuseCubeNew[] cubes;
    public LineRenderer lineRenderer;
    public GameObject Drawer;
    public bool isSolved;
    public Transform DrawerOpenPosition;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        ConnectedCheak();
       
    }



    public void ConnectedCheak()
    {
        foreach (FuseCubeNew cube in cubes)
        {
            if (cube == null)
            {
                Debug.LogError("Cube Missing");
                return;
            }

            if (!cube.isConected)
                return;
        }
        isSolved =true;
        Debug.Log("Woooooooo Patern Complete");
        lineRenderer.startWidth = 0.03f;
        lineRenderer.endWidth = 0.03f;

        lineRenderer.positionCount = cubes.Length;

        for (int i = 0; i < cubes.Length; i++)
        {
            lineRenderer.SetPosition(i, cubes[i].transform.position);
        }
    }
 
 

     public IEnumerator OpenDrawerRoutine()
     {
         float timeElapsed = 0f;
         float duration = 1f;
         Vector3 startPosition = Drawer.transform.localPosition;
         Vector3 targetPosition = DrawerOpenPosition.localPosition;

         while (timeElapsed < duration)
         {
             timeElapsed += Time.deltaTime;
             float t = timeElapsed / duration;
             Drawer.transform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
             yield return null;
         }

         Drawer.transform.localPosition = targetPosition;
     }


}
