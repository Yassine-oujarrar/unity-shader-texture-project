using UnityEngine;
using System.IO;

public class CheckerTextureGenerator : MonoBehaviour
{
    [Header("Paramètres du damier")]
    public Color couleurClair = Color.white; // Couleur des cases claires du damier
    public int tailleTexture = 256;           // Taille totale de la texture (pixels)
    public int nombreCases = 4;               // Nombre de cases par ligne et colonne

    [Header("Texture Générée")]
    public Texture2D textureResultante;       // Référence à la texture générée dynamiquement

    void Start()
    {
        GénérerDamier();     // Crée la texture damier
        SauvegarderTexture(); // Sauvegarde la texture sur disque
    }

    void GénérerDamier()
    {
        // Crée une nouvelle texture vide
        textureResultante = new Texture2D(tailleTexture, tailleTexture);

        int tailleCase = tailleTexture / nombreCases; // Taille d'une case (en pixels)

        // Remplit la texture pixel par pixel
        for (int y = 0; y < tailleTexture; y++)
        {
            for (int x = 0; x < tailleTexture; x++)
            {
                // Détermine si la case est noire ou claire
                bool noir = ((x / tailleCase) + (y / tailleCase)) % 2 == 0;

                // Attribue la couleur en fonction de noir ou clair
                textureResultante.SetPixel(x, y, noir ? Color.black : couleurClair);
            }
        }

        textureResultante.Apply(); // Applique les modifications à la texture

        // Assigne la texture au matériau du Renderer attaché à cet objet
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.mainTexture = textureResultante;
        }
    }

    void SauvegarderTexture()
    {
        // Encode la texture en format PNG
        byte[] bytes = textureResultante.EncodeToPNG();

        // Définit le chemin d’enregistrement dans le projet Unity
        string chemin = Application.dataPath + "/Textures/TextureDamier.png";

        // Écrit le fichier PNG sur disque
        File.WriteAllBytes(chemin, bytes);

        // Affiche un message de confirmation dans la console
        Debug.Log("Texture sauvegardée à : " + chemin);
    }
}
