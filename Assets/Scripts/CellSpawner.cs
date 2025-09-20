using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public class CellSpawner : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject Cell;
    [SerializeField] private GameObject Magnet;
    [SerializeField] private TextMeshProUGUI ScoreText;
    [SerializeField] private ParticleSystem Explosion;

    [Header("Score")]
    [SerializeField] private int score = 0;

    private Animator cameraAnimation;
    private Animator scoreAnimation;
    private Vector3 spawnVectorCell;
    private Vector3 spawnVectorMagnet;

    private void Awake()
    {
        cameraAnimation = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Animator>();
        scoreAnimation = GameObject.FindGameObjectWithTag("Score").GetComponent<Animator>();
    }

    private void Start()
    {
        SpawnCell();
        SpawnMagnet();
    }

    public void SpawnCell()
    {
        float randomX = Random.Range(-12, 12);
        float randomY = Random.Range(-12, 12);

        spawnVectorCell = new Vector3(randomX, 0.5f, randomY);
        Cell.transform.position = spawnVectorCell;
    }

    public void SpawnMagnet()
    {
        float randomX = Random.Range(-14, 14);
        float randomY = Random.Range(-14, 14);

        spawnVectorMagnet = new Vector3(randomX, 0.5f, randomY);
        Magnet.transform.position = spawnVectorMagnet;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            UpdateScore();
            other.GetComponent<PlayerController>().rigidbody.transform.localScale += new Vector3(0.1f, 0.1f, 0.1f); ;
            SpawnCell();
            SpawnMagnet();
            cameraAnimation.SetTrigger("Shake");
            Explosion.Play();
        }

        if (other.CompareTag("Ground") || other.CompareTag("Magnet"))
        {
            SpawnCell();
            Explosion.Play();
        }
    }

    private void UpdateScore()
    {
        score++;
        ScoreText.text = score.ToString();

        if (score % 10 == 0)
            scoreAnimation.SetTrigger("Change");
    }
}
