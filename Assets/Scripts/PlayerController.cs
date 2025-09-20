using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(TrailRenderer))]
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private float speed = 12f;

    [Header("Magnet")]
    [SerializeField] private GameObject Magnet;
    [SerializeField] private ParticleSystem Explosion;
    [SerializeField] private float magneticForce = 10;
    [SerializeField] private float magneticDistence = 10;

    [Header("Trail")]
    [SerializeField] private bool trail = true;
    [Space(7)]
    [SerializeField] private Color firstColor;
    [SerializeField] private Color secondColor;
    [Space(7)]
    [SerializeField] private Color firstColorNew;
    [SerializeField] private Color secondColorNew;
    [Range(0, 1)] public float alpha;

    private Animator cameraAnimation;
    private GradientColorKey[] colorKeys;
    private GradientAlphaKey[] alphaKeys;
    [HideInInspector] public new Rigidbody rigidbody;

    private void Awake()
    {
        cameraAnimation = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Animator>();
        rigidbody = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.T) && trail)
            trail = false;
        else if (Input.GetKeyUp(KeyCode.T) && !trail)
            trail = true;

        GetComponent<TrailRenderer>().enabled = trail;
    }

    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));

        rigidbody.AddForce(movement * speed);

        if (Vector3.Distance(transform.position, Magnet.transform.position) <= magneticDistence)
        {
            rigidbody.AddForce((Magnet.transform.position - transform.position) * magneticForce);

            Gradient gradient = new Gradient();

            colorKeys = new GradientColorKey[2];
            alphaKeys = new GradientAlphaKey[2];

            colorKeys[0].color = firstColorNew;
            colorKeys[0].time = 0;
            colorKeys[1].color = secondColorNew;
            colorKeys[1].time = 1;

            alphaKeys[0].alpha = alpha;
            alphaKeys[0].time = 0;
            alphaKeys[1].alpha = alpha;
            alphaKeys[1].time = 1;

            gradient.SetKeys(colorKeys, alphaKeys);
            GetComponent<TrailRenderer>().colorGradient = gradient;
        }
        else
        {
            Gradient gradient = new Gradient();

            colorKeys = new GradientColorKey[2];
            alphaKeys = new GradientAlphaKey[2];

            colorKeys[0].color = firstColor;
            colorKeys[0].time = 0;
            colorKeys[1].color = secondColor;
            colorKeys[1].time = 1;

            alphaKeys[0].alpha = alpha;
            alphaKeys[0].time = 0;
            alphaKeys[1].alpha = alpha;
            alphaKeys[1].time = 1;

            gradient.SetKeys(colorKeys, alphaKeys);
            GetComponent<TrailRenderer>().colorGradient = gradient;
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Magnet"))
            StartCoroutine(Die());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Respawn"))
            StartCoroutine(Fall());
    }

    private IEnumerator Die()
    {
        Explosion.Play();
        cameraAnimation.SetTrigger("HardShake");
        Destroy(GameObject.FindGameObjectWithTag("Player"));
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator Fall()
    {
        cameraAnimation.SetTrigger("HardShake");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
