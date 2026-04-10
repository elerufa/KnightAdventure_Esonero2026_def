using UnityEngine;
using UnityEngine.UI;

public class AudioMusic : MonoBehaviour
{
    static public AudioSource my_audiosource;
    [SerializeField] Slider volumeSlider;

    void Start()
    {
        my_audiosource = GetComponent<AudioSource>();

        // 1. Carichiamo il volume salvato. Se è la prima volta che apri il gioco, default a 1 (massimo)
        float savedVolume = PlayerPrefs.GetFloat("musicVolume", 1f);

        // 2. Applichiamo SUBITO il volume all'AudioSource (non allo slider)
        my_audiosource.volume = savedVolume;

        // 3. SE siamo nel Menu e lo slider esiste, aggiorniamo la sua grafica
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
        }

        // 4. Avviamo la musica se non sta già suonando
        if (!my_audiosource.isPlaying)
        {
            my_audiosource.Play();
        }
    }

    public void ChangeVolume()
    {
        // Applichiamo la modifica solo se lo slider è presente nella scena
        if (volumeSlider != null)
        {
            my_audiosource.volume = volumeSlider.value;
            PlayerPrefs.SetFloat("musicVolume", volumeSlider.value);
        }
    }
}