using UnityEngine;
using System.Collections;

namespace BaseballLife3D
{
    public class BaseballDemoController : MonoBehaviour
    {
        [Header("Scene references")]
        public Transform ball;
        public Transform plate;
        public Transform strikeZone;
        public Transform bat;
        public Camera gameCamera;

        [Header("Pitch settings")]
        public float pitchDuration = 1.15f;
        public float strikeHalfWidth = 0.42f;
        public float strikeBottom = 0.90f;
        public float strikeTop = 2.05f;
        public float plateZ = 0f;

        private Vector3 pitchStart;
        private Vector3 pitchEnd;
        private float pitchTimer;
        private bool pitchActive;
        private bool pitchResolved;
        private bool swingActive;
        private float swingTimer;
        private float swingAt;
        private int balls;
        private int strikes;
        private int outs;
        private int hits;
        private int homeRuns;
        private int pitchCount;
        private string lastCall = "Pulsa P para lanzar";
        private string lastResult = "Listo";
        private bool showABS = true;
        private Renderer ballRenderer;
        private Material ballMaterial;
        private float pitchTargetX;
        private float pitchTargetY;

        private void Start()
        {
            if (ball != null)
            {
                ballRenderer = ball.GetComponent<Renderer>();
                ballMaterial = ballRenderer != null ? ballRenderer.material : null;
                ball.gameObject.SetActive(false);
            }
            if (strikeZone != null) strikeZone.gameObject.SetActive(showABS);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.P) && !pitchActive) StartPitch();
            if (Input.GetKeyDown(KeyCode.Space)) Swing();
            if (Input.GetKeyDown(KeyCode.R)) ResetPitch();
            if (Input.GetKeyDown(KeyCode.F))
            {
                showABS = !showABS;
                if (strikeZone != null) strikeZone.gameObject.SetActive(showABS);
            }

            if (pitchActive) UpdatePitch();
            if (swingActive)
            {
                swingTimer += Time.deltaTime;
                if (bat != null)
                {
                    float t = Mathf.Clamp01(swingTimer / 0.22f);
                    bat.localRotation = Quaternion.Euler(-65f * Mathf.Sin(t * Mathf.PI), 0f, 0f);
                }
                if (swingTimer >= 0.24f) swingActive = false;
            }
        }

        private void StartPitch()
        {
            if (ball == null) return;
            pitchCount++;
            pitchTimer = 0f;
            pitchActive = true;
            pitchResolved = false;
            pitchStart = new Vector3(Random.Range(-0.28f, 0.28f), 1.72f, 18f);
            pitchEnd = new Vector3(Random.Range(-0.72f, 0.72f), Random.Range(0.58f, 2.30f), plateZ);
            pitchTargetX = pitchEnd.x;
            pitchTargetY = pitchEnd.y;
            ball.position = pitchStart;
            ball.gameObject.SetActive(true);
            if (ballMaterial != null) ballMaterial.color = Color.white;
            lastCall = "Lanzamiento en camino...";
            lastResult = "Sigue la pelota y pulsa ESPACIO para batear";
        }

        private void UpdatePitch()
        {
            pitchTimer += Time.deltaTime;
            float t = Mathf.Clamp01(pitchTimer / pitchDuration);
            float eased = t * t * (3f - 2f * t);
            Vector3 p = Vector3.Lerp(pitchStart, pitchEnd, eased);
            p.y += Mathf.Sin(t * Mathf.PI) * 0.18f;
            ball.position = p;

            if (t >= 1f && !pitchResolved)
            {
                pitchResolved = true;
                pitchActive = false;
                ResolveABS();
                ball.gameObject.SetActive(false);
            }
        }

        private void Swing()
        {
            if (bat != null)
            {
                swingActive = true;
                swingTimer = 0f;
            }

            if (!pitchActive || pitchResolved)
            {
                lastResult = "No hay lanzamiento para batear";
                return;
            }

            float t = pitchTimer / pitchDuration;
            float timingError = Mathf.Abs(t - 0.88f);
            bool inReach = Mathf.Abs(ball.position.x) < 1.05f && ball.position.y > 0.48f && ball.position.y < 2.55f;

            if (timingError < 0.105f && inReach)
            {
                pitchResolved = true;
                pitchActive = false;
                bool homeRun = timingError < 0.035f && Random.value < 0.28f;
                bool hit = homeRun || Random.value < Mathf.Lerp(0.22f, 0.78f, 1f - timingError / 0.105f);
                if (hit)
                {
                    hits++;
                    if (homeRun) homeRuns++;
                    lastCall = "CONTACTO";
                    lastResult = homeRun ? "¡HOME RUN! La pelota salió del estadio." : "¡HIT! Contacto sólido.";
                    if (ballMaterial != null) ballMaterial.color = new Color(1f, 0.72f, 0.2f);
                    StartCoroutine(ShowBallAfterHit());
                }
                else
                {
                    AddStrike("Swing fallido");
                }
            }
            else if (t > 0.78f)
            {
                pitchResolved = true;
                pitchActive = false;
                AddStrike("Swing tarde");
                ball.gameObject.SetActive(false);
            }
            else
            {
                lastResult = "Swing temprano";
            }
        }

        private IEnumerator ShowBallAfterHit()
        {
            Vector3 origin = ball.position;
            Vector3 target = origin + new Vector3(Random.Range(-8f, 8f), Random.Range(2f, 8f), -Random.Range(12f, 28f));
            float elapsed = 0f;
            while (elapsed < 0.75f)
            {
                elapsed += Time.deltaTime;
                ball.position = Vector3.Lerp(origin, target, elapsed / 0.75f);
                yield return null;
            }
            ball.gameObject.SetActive(false);
        }

        private void ResolveABS()
        {
            bool strike = Mathf.Abs(pitchTargetX) <= strikeHalfWidth &&
                          pitchTargetY >= strikeBottom && pitchTargetY <= strikeTop;
            if (strike)
            {
                lastCall = "ABS: STRIKE";
                if (strikes < 2) strikes++;
                else { outs++; strikes = 0; balls = 0; }
            }
            else
            {
                lastCall = "ABS: BALL";
                balls++;
                if (balls >= 4)
                {
                    lastResult = "Base por bolas";
                    balls = 0;
                    strikes = 0;
                }
            }
            if (lastResult == "Lanzamiento en camino..." || lastResult.StartsWith("Sigue"))
                lastResult = "La zona ABS revisó el punto de cruce del plato.";
        }

        private void AddStrike(string reason)
        {
            lastCall = reason + " · STRIKE";
            if (strikes < 2) strikes++;
            else { outs++; strikes = 0; balls = 0; lastResult = "Ponche: tercer strike."; }
        }

        private void ResetPitch()
        {
            pitchActive = false;
            pitchResolved = false;
            swingActive = false;
            if (ball != null) ball.gameObject.SetActive(false);
            lastCall = "Cuenta reiniciada";
            balls = 0;
            strikes = 0;
            outs = 0;
        }

        private void OnGUI()
        {
            GUI.color = Color.white;
            GUI.Box(new Rect(16, 16, 300, 164), "");
            GUI.Label(new Rect(30, 28, 270, 25), "<b>BASEBALL LIFE 3D · PRACTICE</b>");
            GUI.Label(new Rect(30, 58, 260, 22), "Cuenta: " + balls + " bolas  ·  " + strikes + " strikes");
            GUI.Label(new Rect(30, 82, 260, 22), "Outs: " + outs + "   Lanzamientos: " + pitchCount);
            GUI.Label(new Rect(30, 106, 260, 22), "Hits: " + hits + "   HR: " + homeRuns);
            GUI.Label(new Rect(30, 136, 270, 24), "P = Lanzar   ESPACIO = Batear   R = Reset");
            GUI.Box(new Rect(16, Screen.height - 92, 440, 72), "");
            GUI.Label(new Rect(30, Screen.height - 82, 410, 24), "<b>" + lastCall + "</b>");
            GUI.Label(new Rect(30, Screen.height - 56, 410, 24), lastResult);
            if (showABS)
                GUI.Label(new Rect(Screen.width - 220, 20, 200, 25), "ABS ZONE · F para ocultar");
        }
    }
}
