using System.Xml.Serialization;
using UnityEngine;

public class ScrollObjcts : MonoBehaviour
{
    public float speed = 1.0f;
    public float startPositson;
    public float endPositson;

    void Update()
    {
        transform.Translate(-1 * speed * Time.deltaTime, 0, 0);
        if (transform.position.x <= endPositson) ScrollEnd();
    }
    void ScrollEnd()
    {
        float diff = transform.position.x - endPositson;
        Vector3 restartPosition = transform.position;
        restartPosition.x = startPositson + diff;
        transform.position = restartPosition;
        SendMessage("OnScrollEnd", SendMessageOptions.DontRequireReceiver);
    }
}
