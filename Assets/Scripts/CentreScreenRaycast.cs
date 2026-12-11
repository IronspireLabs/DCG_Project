using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CenterScreenRaycast : MonoBehaviour
{
    public float maxDistance = 5.7f;
    public LayerMask pickupLayer;
    public GameObject pickupUI;
    public GameObject pickUpObj;
    public Animator anim;
    public GameObject fpsCam;
    public GameObject ringPickedUpUI;

    public GameObject piTerminalUI;

    public bool hasRingOn;

    public LayerMask ringHitLayer;
    public GameObject ringHitUI;

    public Text targetText;
    public GameObject textBackground;

    public AudioSource playeraudio;
    public AudioClip equip;
    public AudioClip wear;
    public AudioClip scan;
    private void Start()
    {
        hasRingOn = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Camera.main == null) return;

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, pickupLayer))
        {
            pickupUI.SetActive(true);
            ringHitUI.SetActive(false);
            if (hit.collider != null && IsInteractPressed())
            {
                StartCoroutine(Interact(hit.collider));
            }
        }
        else if (Physics.Raycast(ray, out RaycastHit hitmastree, maxDistance, ringHitLayer) && hasRingOn)
        {
            pickupUI.SetActive(false);
            ringHitUI.SetActive(true);
            if (hitmastree.collider != null && IsInteractPressed())
            {
                StartCoroutine(RingHit(hitmastree.collider));
            }
        }
        else
        {
            pickupUI.SetActive(false);
            ringHitUI.SetActive(false);
        }
    }

    bool IsInteractPressed()
    {
        bool enterPressed = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
        bool southPressed = Gamepad.current != null && Gamepad.current.buttonWest.wasPressedThisFrame;
        return enterPressed || southPressed;
    }

    public IEnumerator Interact(Collider target)
    {
        Debug.Log("Interacting with: " + target.gameObject.name);
        pickUpObj.SetActive(false);
        pickupUI.SetActive(false);
        anim.SetTrigger("Pickup");
        playeraudio.PlayOneShot(equip);
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Cut to fps cutscene");
        fpsCam.SetActive(true);
        anim.SetBool("Wear", true);
        yield return new WaitForSeconds(0.85f);
        playeraudio.PlayOneShot(wear);
        anim.SetBool("Wear2", true);
        ringPickedUpUI.SetActive(true);
        yield return new WaitForSeconds(1.25f);
        anim.SetBool("Wear", false);
        anim.SetBool("Wear2", false);
        fpsCam.SetActive(false);
        hasRingOn = true;
        piTerminalUI.SetActive(true);
    }
    public IEnumerator RingHit(Collider target)
    {
        Debug.Log("Ring hit: " + target.gameObject.name);
        anim.SetBool("RingHit", true);
        playeraudio.PlayOneShot(scan);
        yield return new WaitForSeconds(1f);
        playeraudio.PlayOneShot(scan);
        yield return new WaitForSeconds(1f);
        target.gameObject.SetActive(false);
        ringHitUI.SetActive(false);
        anim.SetBool("RingHit", false);
        StartCoroutine(ShowText(target));
    }

    public IEnumerator ShowText(Collider target)
    {
        target.gameObject.GetComponent<Target>().audioSource.Play();
        targetText.text = target.gameObject.GetComponent<Target>().targetText;
        textBackground.SetActive(true);
        yield return new WaitForSeconds(3f);
        targetText.text = "";
        textBackground.SetActive(false);
    }
}
