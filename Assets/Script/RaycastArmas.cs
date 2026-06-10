using UnityEngine;

public class RaycastArmas : MonoBehaviour
{
    public Camera cameraDoJogador;
    public float distancia = 10f;
    public LayerMask camadasAtingiveis = ~0;

    public Color corDoAlvo = Color.red;
    public string tagAlvo = "alvo";
    public Color corDoLaser = Color.red;
    public float larguraLaser = 0.05f;
    public float tempoLaser = 0.12f;

    public float forcaEmpurrao = 500f;

    public GameObject prefabImpacto;
    public float tempoParaDestruirPrefab = 2f;

    public Material materialMarcador;
    public float tamanhoMarcador = 0.2f;
    public float tempoParaDestruirMarcador = 3f;

    private void Awake()
    {
        if (cameraDoJogador == null)
        {
            cameraDoJogador = Camera.main;
        }
    }

    private void Update()
    {
        if (cameraDoJogador == null)
        {
            Debug.LogWarning("A camera do jogador nao foi configurada.");
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            MudarCorDoAlvo(ray);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Ray ray = cameraDoJogador.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            EmpurrarObjeto(ray);
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cameraDoJogador.ScreenPointToRay(Input.mousePosition);
            InstanciarPrefabECriarMarcador(ray);
        }
    }

    private void MudarCorDoAlvo(Ray ray)
    {
        Debug.DrawRay(ray.origin, ray.direction * distancia, Color.red, 2f);
        Vector3 pontoFinal = ray.origin + ray.direction * distancia;

        if (Physics.Raycast(ray, out RaycastHit hit, distancia, camadasAtingiveis))
        {
            pontoFinal = hit.point;

            if (TemTag(hit.collider, tagAlvo))
            {
                Renderer rendererDoAlvo = hit.collider.GetComponent<Renderer>();

                if (rendererDoAlvo != null)
                {
                    rendererDoAlvo.material.color = corDoAlvo;
                }
            }

            Debug.Log("Ray 1 - new Ray acertou: " + hit.collider.name);
        }

        CriarLaser(ray.origin, pontoFinal);
    }

    private void EmpurrarObjeto(Ray ray)
    {
        Debug.DrawRay(ray.origin, ray.direction * distancia, Color.blue, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, distancia, camadasAtingiveis))
        {
            Rigidbody rb = hit.collider.attachedRigidbody;

            if (rb != null)
            {
                rb.AddForce(ray.direction * forcaEmpurrao);
            }

            Debug.Log("Ray 2 - ViewportPointToRay acertou: " + hit.collider.name);
        }
    }

    private void InstanciarPrefabECriarMarcador(Ray ray)
    {
        Debug.DrawRay(ray.origin, ray.direction * distancia, Color.green, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, distancia, camadasAtingiveis))
        {
            if (prefabImpacto != null)
            {
                Quaternion rotacao = Quaternion.LookRotation(hit.normal);
                GameObject impacto = Instantiate(prefabImpacto, hit.point, rotacao);
                Destroy(impacto, tempoParaDestruirPrefab);
            }

            CriarMarcadorPrimitivo(hit);
            Debug.Log("Ray 3 - ScreenPointToRay acertou: " + hit.collider.name);
        }
    }

    private void CriarMarcadorPrimitivo(RaycastHit hit)
    {
        GameObject marcador = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        marcador.name = "Marcador_Criado_Por_Codigo";
        marcador.transform.position = hit.point + hit.normal * 0.05f;
        marcador.transform.localScale = Vector3.one * tamanhoMarcador;

        Collider colliderMarcador = marcador.GetComponent<Collider>();

        if (colliderMarcador != null)
        {
            colliderMarcador.enabled = false;
        }

        Renderer rendererMarcador = marcador.GetComponent<Renderer>();

        if (rendererMarcador != null)
        {
            if (materialMarcador != null)
            {
                rendererMarcador.material = materialMarcador;
            }
            else
            {
                rendererMarcador.material.color = Color.yellow;
            }
        }

        Destroy(marcador, tempoParaDestruirMarcador);
    }

    private void CriarLaser(Vector3 origem, Vector3 destino)
    {
        GameObject laser = new GameObject("Laser_Raycast_Cor");
        LineRenderer linha = laser.AddComponent<LineRenderer>();

        linha.positionCount = 2;
        linha.SetPosition(0, origem);
        linha.SetPosition(1, destino);
        linha.startWidth = larguraLaser;
        linha.endWidth = larguraLaser;
        linha.startColor = corDoLaser;
        linha.endColor = corDoLaser;

        Material materialLaser = new Material(Shader.Find("Sprites/Default"));
        materialLaser.color = corDoLaser;
        linha.material = materialLaser;

        Destroy(laser, tempoLaser);
        Destroy(materialLaser, tempoLaser);
    }

    private bool TemTag(Collider colliderAtingido, string nomeDaTag)
    {
        return !string.IsNullOrEmpty(nomeDaTag)
            && colliderAtingido.CompareTag(nomeDaTag);
    }
}
