using UnityEngine;
using UnityEngine.SceneManagement;

public class CreatureSceneLoader : MonoBehaviour
{
    public CreatureCustomizer creatureCustomizer;

    public void OpenInteraction()
    {
        // Save the current creature.
        creatureCustomizer.SaveCurrentConfiguration();

        // Switch scenes.
        SceneManager.LoadScene("PokeInteraction");
    }

    public void ReturnToCreator()
    {
        SceneManager.LoadScene("PokeCreator");
    }
}
