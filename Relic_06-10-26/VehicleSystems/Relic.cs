using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Relic : Clickable
{
    [SerializeField] private Transform button;
    [SerializeField] private Slider slider;

    [Space(10)]
    [SerializeField] private float buttonDipAmount;
    [Range(0f, 100f)]
    [SerializeField] private float decreaseSpeed;
    [Range(0f, 100f)]
    [SerializeField] private float increaseAmount;

    [Space(10)]
    [SerializeField] private AudioSource[] relicAudioSources;
    [Range(0f, 100f)]
    [SerializeField] private float startDestabilizingIntegrity;
    [SerializeField] private float maxShakeMagnitude;

    private float integrity;

    private int[] audioSourceIDs;

    private Vector3 buttonOrigin;

    private Quaternion rotationOrigin;

    private float shakeMagnitude;

    private IEnumerator shakeEnumerator;

    protected override void Start()
    {
        base.Start();
        buttonOrigin = button.localPosition;
        integrity = 100f;

        audioSourceIDs = SoundFXManager.Instance.PlaySoundFX(relicAudioSources, transform, 0f, false);

        rotationOrigin = transform.localRotation;
    }

    private void Update()
    {
        DecreaseBar();
        AdjustRelicVolume();
        slider.value = integrity / 100;

        ShakeRelic();
    }

    public override void Click()
    {
        if (!isClickable)
            return;

        Vector3 buttonPos = buttonOrigin;
        buttonPos.y -= buttonDipAmount;
        button.localPosition = buttonPos;
        IncreaseBar();
        InputManager.OnMouseUp += MouseUp;
    }

    private void MouseUp()
    {
        button.localPosition = buttonOrigin;
        InputManager.OnMouseUp -= MouseUp;
    }

    private void IncreaseBar()
    {
        integrity += increaseAmount;
        integrity = Mathf.Clamp(integrity, 0f, 100f);
    }

    private void DecreaseBar()
    {
        integrity -= decreaseSpeed * Time.deltaTime;
        integrity = Mathf.Clamp(integrity, 0f, 100f);
    }

    private void AdjustRelicVolume()
    {
        float newVolume = Mathf.Clamp(1f, 0f, integrity / startDestabilizingIntegrity);
        if (newVolume < 1)
        {
            SoundFXManager.Instance.AdjustSFXVolumeByID(audioSourceIDs, newVolume);
        }
        else
        {
            SoundFXManager.Instance.AdjustSFXVolumeByID(audioSourceIDs, 0);
        }
    }

    private void ShakeRelic()
    {
        if(integrity < startDestabilizingIntegrity)
        {
            if(shakeEnumerator == null)
            {
                shakeEnumerator = Shake();
                StartCoroutine(shakeEnumerator);
            }
        }
        else
        {
            if (shakeEnumerator != null)
            {
                StopCoroutine(shakeEnumerator);
                shakeEnumerator = null;
            }
            transform.localRotation = rotationOrigin;
        }
    }

    private IEnumerator Shake()
    {
        while (integrity < startDestabilizingIntegrity)
        {
            shakeMagnitude = Mathf.Lerp(maxShakeMagnitude, 0f, integrity / startDestabilizingIntegrity);

            float x = Random.Range(-shakeMagnitude, shakeMagnitude);
            float y = Random.Range(-shakeMagnitude, shakeMagnitude);
            float z = Random.Range(-shakeMagnitude, shakeMagnitude);
            transform.localRotation = rotationOrigin * Quaternion.Euler(x, y, z);

            shakeEnumerator = null;
            yield return null;
        }
    }
}
