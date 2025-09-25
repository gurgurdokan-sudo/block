using UnityEngine;

public class Block : MonoBehaviour
{
    public float minHeight;
    public float maxHeight;
    public GameObject root;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeHeight();
    }

    void ChangeHeight()
    {
        float height = Random.Range(minHeight, maxHeight);
        root.transform.localPosition = new Vector3(0f, height, 0);

    }
    void OnScrollEnd()
    {
        ChangeHeight();

    }

}