using UnityEngine;

public class EnemigoInteligente : MonoBehaviour
{
    public enum Estado { Patrulla, Persecucion, Retorno }

    [Header("Referencias")]
    public Transform posA;
    public Transform posB;
    public Transform targetCharacter;

    [Header("Movimiento")]
    public float speed = 3f;
    public float minDistnce = 2f;

    [Header("Detección")]
    public float rangoDeteccion = 7f;
    [Range(1f, 360f)] public float anguloVision = 90f;

    [Header("Abandono (opción B: distancia al segmento AB)")]
    public float distanciaAbandono = 8f;

    [Header("Solo lectura")]
    public Estado estado = Estado.Patrulla;

    private Vector3 target;
    private Vector3 puntoRetorno;

    private void Start()
    {
        target = posB.position;
    }

    
    private void OnValidate()
    {
        distanciaAbandono = Mathf.Max(distanciaAbandono, 0.2f);
        rangoDeteccion = Mathf.Clamp(rangoDeteccion, 0f, distanciaAbandono - 0.1f);
    }

    private void Update()
    {
        switch (estado)
        {
            case Estado.Patrulla:
                if (Looking()) estado = Estado.Persecucion;
                else PingPong();
                break;

            case Estado.Persecucion:
                if (targetCharacter == null || FueraDelTerritorio())
                {
                    puntoRetorno = PuntoMasCercano(transform.position);
                    estado = Estado.Retorno;
                }
                else Follower();
                break;

            case Estado.Retorno:
                Retornar();
                break;
        }
    }

    private void PingPong()
    {
        Mirar(target);
        transform.position = Vector3.MoveTowards(transform.position,
            target, speed * Time.deltaTime);
        Vector3 goals = target - transform.position;
        if (goals.sqrMagnitude < .001f)
            target = (target == posB.position) ? posA.position : posB.position;
    }

    private void Follower()
    {
        if (targetCharacter == null) return;

        Mirar(targetCharacter.position);
        Vector3 direction = targetCharacter.position - transform.position;

        if (direction.sqrMagnitude > minDistnce * minDistnce)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                targetCharacter.position, speed * Time.deltaTime);
        }
    }

    private bool Looking()
    {
        if (targetCharacter == null) return false;

        Vector3 direction = targetCharacter.position - transform.position;
        float sqr = direction.sqrMagnitude;

        if (sqr > rangoDeteccion * rangoDeteccion) return false;
        if (sqr < 0.0001f) return true;

        float umbral = Mathf.Cos(anguloVision * 0.5f * Mathf.Deg2Rad);
        return Vector3.Dot(transform.forward, direction.normalized) >= umbral;
    }

    private void Retornar()
    {
        Mirar(puntoRetorno);
        transform.position = Vector3.MoveTowards(transform.position,
            puntoRetorno, speed * Time.deltaTime);

        if ((puntoRetorno - transform.position).sqrMagnitude < .001f)
            estado = Estado.Patrulla;
    }

    private Vector3 PuntoMasCercano(Vector3 p)
    {
        Vector3 ab = posB.position - posA.position;
        if (ab.sqrMagnitude < 0.0001f) return posA.position;

        float t = Mathf.Clamp01(Vector3.Dot(p - posA.position, ab) / ab.sqrMagnitude);
        return posA.position + ab * t;
    }

    private bool FueraDelTerritorio()
    {
        Vector3 separacion = transform.position - PuntoMasCercano(transform.position);
        return separacion.sqrMagnitude > distanciaAbandono * distanciaAbandono;
    }

    private void Mirar(Vector3 punto)
    {
        Vector3 d = punto - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.0001f) transform.forward = d.normalized;
    }

  
}
