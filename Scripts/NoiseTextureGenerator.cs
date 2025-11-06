using UnityEngine;
//  Importe la bibliothèque Unity pour utiliser MonoBehaviour, Texture2D, Renderer etc.

public class NoiseTextureGenerator : MonoBehaviour
{
    [Header("Paramètres du bruit")] //  Ajoute un titre visible dans l'Inspector Unity pour organiser les variables

    public int taille = 64; //  Taille de la texture (64x64 pixels par défaut)
    public Texture2D textureBruit; //  Variable qui contiendra la texture de bruit générée

    void Start()
    {
        GénérerTexture(); //  Dès que la scène démarre, on appelle la fonction pour générer la texture de bruit
    }

    void GénérerTexture()
    {
        textureBruit = new Texture2D(taille, taille); //  Crée une nouvelle texture 2D de la taille spécifiée

        //  Parcourt tous les pixels de la texture
        for (int y = 0; y < taille; y++)
        {
            for (int x = 0; x < taille; x++)
            {
                float gris = Random.Range(0f, 1f); //  Tire une valeur aléatoire entre 0 (noir) et 1 (blanc)
                Color couleur = new Color(gris, gris, gris); //  Crée une couleur en niveaux de gris basée sur la valeur générée
                textureBruit.SetPixel(x, y, couleur); //  Affecte cette couleur au pixel (x, y)
            }
        }

        textureBruit.Apply(); //  Applique toutes les modifications sur la texture (rafraîchit l'affichage en mémoire)

        Renderer rend = GetComponent<Renderer>(); //  Cherche le composant Renderer attaché au même GameObject
        if (rend != null)
        {
            rend.material.mainTexture = textureBruit; //  Applique la texture de bruit générée comme texture principale du matériau
        }
    }
}
