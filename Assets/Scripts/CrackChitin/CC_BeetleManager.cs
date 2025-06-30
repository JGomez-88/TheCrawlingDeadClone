using System.Collections;
using UnityEngine;

public class CC_BeetleManager : MonoBehaviour
{
    public GameObject beetlePrefab;
    public GameObject targetPrefab;
    public Transform spawnPoint;
    public Transform middlePoint;
    public Transform exitPoint;
    public GameObject targetContainer;
    public GameObject beetleContainer;
    public int targetCount = 10;

    private GameObject currentBeetle;
    private float lingerTime;
    private float targetScale;
    private float moveTime = 1f;
    private Coroutine beetleRoutineInstance;
    private bool beetleLeavingEarly = false;

    // Difficulty adjustments
    public void SetDifficulty()
    {
        GameDifficulty difficulty = GlobalSettings.difficulty;
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                lingerTime = 9f;
                targetScale = 25;
                break;
            case GameDifficulty.Normal:
                lingerTime = 4.5f;
                targetScale = 21;
                break;
            case GameDifficulty.Hard:
                lingerTime = 3.5f;
                targetScale = 15;
                break;
        }
        if (FindObjectOfType<CC_GameManager>().hasOviStrengthTrait == true)
        {
            targetScale += 2;
        }
    }

    public void End()
    {
        ClearTargets();
        if (beetleRoutineInstance != null)
        {
            StopCoroutine(beetleRoutineInstance);
        }
        if (currentBeetle != null)
        {
            Destroy(currentBeetle);
            currentBeetle = null;
        }
    }


    public void SpawnNewBeetle()
    {
        currentBeetle = Instantiate(beetlePrefab, spawnPoint.position, Quaternion.identity);
        currentBeetle.transform.parent = beetleContainer.transform;
        SetBeetleState(currentBeetle, "NormalWalk");
        beetleRoutineInstance = StartCoroutine(BeetleRoutine());
    }

    private IEnumerator BeetleRoutine()
    {
        beetleLeavingEarly = false;
        MoveBeetleToPosition(middlePoint.position);
        yield return new WaitForSeconds(moveTime);
        
        SetBeetleState(currentBeetle, "Idle");
        SpawnTargets();

        float elapsedTime = 0f;
        while (elapsedTime < lingerTime)
        {
            if (beetleLeavingEarly)
                break;
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        // Delay before clearing targets.
        yield return new WaitForSeconds(0.1f);
        ClearTargets();

        if (beetleLeavingEarly)
        {
            SetBeetleState(currentBeetle, "InfectedWalk");
        }
        else
        {
            SetBeetleState(currentBeetle, "NormalWalk");
        }
        MoveBeetleToPosition(exitPoint.position);
        yield return new WaitForSeconds(moveTime);

        if (currentBeetle != null)
        {
            Destroy(currentBeetle);
            SpawnNewBeetle();
        }
    }


    private void MoveBeetleToPosition(Vector3 targetPosition)
    {
        if (currentBeetle != null)
        {
            StartCoroutine(MoveOverTime(currentBeetle.transform, targetPosition, moveTime));
        }
    }

    private IEnumerator MoveOverTime(Transform obj, Vector3 destination, float duration)
    {
        if (obj == null)
            yield break;
            
        Vector3 startPosition = obj.position;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (obj == null)
                yield break;
                
            obj.position = Vector3.Lerp(startPosition, destination, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (obj != null)
        {
            obj.position = destination;
        }
    }


    private void ClearTargets()
    {
        // Copy the container's children to an array to avoid destroying the targets while iterating
        Transform[] children = new Transform[targetContainer.transform.childCount];
        for (int i = 0; i < children.Length; i++)
        {
            children[i] = targetContainer.transform.GetChild(i);
        }
        foreach (Transform child in children)
        {
            if(child != null)
                Destroy(child.gameObject);
        }
    }

    private void SpawnTargets()
    {
        if (currentBeetle == null) return;
        float beetleWidth = 340f;
        float beetleHeight = 140f;

        for (int i = 0; i < targetCount; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2);
                float radius = Mathf.Sqrt(Random.Range(0f, 1f));
                float xOffset = radius * Mathf.Cos(angle) * beetleWidth;
                float yOffset = radius * Mathf.Sin(angle) * beetleHeight;
                Vector3 spawnPosition = new Vector3(xOffset - 45, yOffset + 10, 0);
                GameObject target = Instantiate(targetPrefab, spawnPosition, Quaternion.identity);
                target.transform.SetParent(targetContainer.transform, worldPositionStays: false);
                target.transform.localScale = new Vector3(targetScale, targetScale, 1);
            }
    }

    public void IsLastTarget()
    {
        if (targetContainer.transform.childCount == 1)
        {
            FindObjectOfType<CC_GameManager>().PlayInfectSound();
            FindObjectOfType<CC_GameManager>().AddScore(2);
            FindObjectOfType<CC_GameManager>().fullInfections += 1;
            if (FindObjectOfType<CC_GameManager>().hasFlexAbTrait == true)
            {
                FindObjectOfType<CC_GameManager>().AddScore(2);
            }
            beetleLeavingEarly = true;
        }
    }

    private void SetBeetleState(GameObject beetle, string state)
    {
        CC_BeetleStates stateController = beetle.GetComponent<CC_BeetleStates>();
        if (stateController != null)
        {
            stateController.SetState(state);
        }
    }
}
