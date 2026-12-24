using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BallCatch : MonoBehaviour
{
    public float speed = 8;
    public float ballSpeed = 4;

    float score = 0;
    Transform player;
    GameObject ball;
    Text text;

    void Start()
    {
        player = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
        player.localScale = new Vector3(2, 0.4f, 1);
        player.position = new Vector3(0, -4, 0);
        ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.transform.localScale = Vector3.one * 0.6f;
        Spawn();
        text = MakeText();
    }

    void Update()
    {
        Keyboard key = Keyboard.current;
        if (key == null) return;
        float x = player.position.x;
        if (key.aKey.isPressed || key.leftArrowKey.isPressed) x -= speed * Time.deltaTime;
        if (key.dKey.isPressed || key.rightArrowKey.isPressed) x += speed * Time.deltaTime;
        player.position = new Vector3(Mathf.Clamp(x, -7, 7), -4, 0);
        ball.transform.position += Vector3.down * ballSpeed * Time.deltaTime;
        if (Vector3.Distance(ball.transform.position, player.position) < 1.2f)
        {
            score++;
            text.text = "Score " + score;
            Spawn();
        }
        if (ball.transform.position.y < -4f)
        {
            score = 0;
            text.text = "Score 0";
            Spawn();
        }
    }

    void Spawn()
    {
        ball.transform.position = new Vector3(Random.Range(-7, 7), 5, 0);
    }

    Text MakeText()
    {
        GameObject canvas = new GameObject("Canvas");
        canvas.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.AddComponent<CanvasScaler>();
        canvas.AddComponent<GraphicRaycaster>();
        GameObject obj = new GameObject("Text");
        obj.transform.SetParent(canvas.transform, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(24, -24);
        rect.sizeDelta = new Vector2(300, 40);
        Text t = obj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 28;
        t.color = Color.white;
        t.text = "Score 0";
        return t;
    }
}
