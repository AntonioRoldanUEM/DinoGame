
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DinoGame : MonoBehaviour
{
    public GameObject dino;
    public Rigidbody2D rb;
    public List<GameObject> cactus;
    public GameObject pterosaurio;
    public GameObject gameOverScreen;
    public GameObject botonReiniciar;
    public Text puntuacionTexto;

    public float tiempoEntreObstaculos = 2f;
    public float posicionCactusX = 12f;
    public float posicionCactusY = 0f;
    public float posicionPterosaurioX = 12f;
    public float posicionPterosaurioY = 1f;
    public float velocidad = 5f;
    public List<GameObject> cosas;

    public Vector2 cajaNormal, cajaAgachado, posicionCajaNormal, posicionCajaAgachado;

    public float salto = 7f;
    private float altura = 0;
    private float tiempo = 0;
    private float tiempoPuntos = 0;

    public bool muerto = false;
    public int puntos = 0;

    public Text recordTexto;
    public int record;

    public GameObject suelo1;
    public GameObject suelo2;
    public float anchoSuelo = 37.5f; // ME LO HA CHIVADO EL BOX COLLIDER

    void Start()
    {
        rb = dino.GetComponent<Rigidbody2D>();

        altura = dino.transform.position.y;

        cosas = new List<GameObject>();

        gameOverScreen.SetActive(false);

        puntos = 0;
        puntuacionTexto.text = puntos.ToString("D6");

        BoxCollider2D cajaDino = dino.GetComponent<BoxCollider2D>();
        cajaNormal = cajaDino.size;
        posicionCajaNormal = cajaDino.offset;

        cajaAgachado = new Vector2(1.5f, 0.7f);
        posicionCajaAgachado = new Vector2(0, -0.3f);


        // PUNTUACIÓN MÁS ALTA
        record = PlayerPrefs.GetInt("HighScore", 0);
        recordTexto.text = "HI:" + record.ToString("D6");
    }

    void Update()
    {
        if(muerto == false)
        {
            // SALTO

            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (dino.transform.position.y <= altura + 0.05f &&
                    Mathf.Abs(rb.linearVelocity.y) < 0.1f)
                {
                    // Saltar
                    rb.linearVelocity = new Vector2(
                        rb.linearVelocity.x, salto);
                }
                else
                {
                    if (dino.transform.position.y > altura + 0.05f)
                    {
                        // Ya esta saltando
                    }
                }
            }


            // AGACHARSE

            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                if (dino.transform.position.y <= altura + 0.05f)
                {
                    BoxCollider2D cajaDino = dino.GetComponent<BoxCollider2D>();
                    cajaDino.size = cajaAgachado;
                    cajaDino.offset = posicionCajaAgachado;

                    dino.GetComponent<Animator>().SetBool("duck", true);
                }
            }
            else
            {
                BoxCollider2D cajaDino = dino.GetComponent<BoxCollider2D>();
                cajaDino.size = cajaNormal;
                cajaDino.offset = posicionCajaNormal;

                dino.GetComponent<Animator>().SetBool("duck", false);
            }


            // OBSTACULOS

            tiempo += Time.deltaTime;

            if (tiempo >= tiempoEntreObstaculos)
            {
                int tipoDeObstaculo = Random.Range(0, 2);

                if(tipoDeObstaculo == 0)
                {
                    // Cactus

                    GameObject random = cactus[Random.Range(0, cactus.Count-1)];

                    GameObject nuevo = Instantiate(
                        random,
                        new Vector3(posicionCactusX, posicionCactusY, 0),
                        Quaternion.identity
                    );

                    cosas.Add(nuevo);
                }
                else if (tipoDeObstaculo == 1)
                {
                    //Pterosaurio

                    GameObject nuevo = Instantiate(
                        pterosaurio,
                        new Vector3(posicionPterosaurioX, posicionPterosaurioY, 0),
                        Quaternion.identity
                    );

                    cosas.Add(nuevo);
                }

                tiempo = 0;
                tiempoEntreObstaculos = Random.Range(1.5f, 3f);
            }


            // MOVIMIENTO OBSTACULOS Y COLISIONES

            for (int i = cosas.Count - 1; i >= 0; i--)
            {
                if (cosas[i] != null)
                {
                    cosas[i].transform.Translate(
                        Vector3.left * velocidad * Time.deltaTime
                    );

                    // ¡FUNCIONA! ¡¡NO TOCAR!!

                    if (dino.GetComponent<Collider2D>().bounds.Intersects(
                        cosas[i].GetComponent<Collider2D>().bounds))
                    {
                        muerto = true;
                        gameOverScreen.SetActive(true);

                        dino.GetComponent<Animator>().SetBool("muerto", muerto);


                        // GUARDAR LA PUNTUACIÓN?

                        if (puntos > record)
                        {
                            record = puntos;
                            PlayerPrefs.SetInt("HighScore", record);
                            PlayerPrefs.Save();
                        }

                        recordTexto.text = "HI:" + record.ToString("D6");


                        // CHATGPT DICE QUE ESTO FUNCIONA (?)

                        botonReiniciar.GetComponent<Button>().onClick.AddListener(() =>
                        {
                            // REINICIO
                            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                        });
                    }

                    if (cosas[i].transform.position.x < -15f)
                    {
                        Destroy(cosas[i]);
                        cosas.RemoveAt(i);
                    }
                }
                else
                {
                    cosas.RemoveAt(i);
                }
            }


            // PUNTUACION

            tiempoPuntos += Time.deltaTime;

            if (tiempoPuntos >= 0.1f)
            {
                puntos += 1;
                puntuacionTexto.text = puntos.ToString("D6");
                tiempoPuntos = 0;
            }


            // DIFICULTAD

            if (puntos > 2000)
            {
                velocidad = 9f;
            }
            else
            {
                if (puntos > 1500)
                {
                    velocidad = 8f;
                }
                else
                {
                    if (puntos > 1000)
                    {
                        velocidad = 7f;
                    }
                    else
                    {
                        if (puntos > 500)
                        {
                            velocidad = 6f;
                        }
                        else
                        {
                            velocidad = 5f;
                        }
                    }
                }
            }


            // MOVIMIENTO DEL SUELO

            suelo1.transform.Translate(
                Vector3.left * velocidad * Time.deltaTime
            );

            suelo2.transform.Translate(
                Vector3.left * velocidad * Time.deltaTime
            );

            if (suelo1.transform.position.x < -anchoSuelo)
            {
                suelo1.transform.position = new Vector3(
                    suelo2.transform.position.x + anchoSuelo,
                    suelo1.transform.position.y,
                    suelo1.transform.position.z
                );
            }
            else
            {
                if (suelo2.transform.position.x < -anchoSuelo)
                {
                    suelo2.transform.position = new Vector3(
                        suelo1.transform.position.x + anchoSuelo,
                        suelo2.transform.position.y,
                        suelo2.transform.position.z
                    );
                }
            }
        }
    }
}
