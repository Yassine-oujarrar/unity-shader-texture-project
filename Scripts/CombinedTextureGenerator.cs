using UnityEngine;

public class CombinedTextureGenerator : MonoBehaviour
{
    // Textures d'entrée
    public Texture2D textureDamier;  // Texture de base (damier noir/blanc)
    public Texture2D textureBruit;   // Texture de bruit/grain à répéter

    // Paramètres de personnalisation
    public Color couleurClair = Color.yellow; // Couleur appliquée sur les cases claires
    public int nombreCases = 4;                // Nombre de cases dans le damier

    // Texture générée
    public Texture2D textureCombinee;          // Résultat final (damier + bruit coloré)

    void Start()
    {
        GénérerTextureCombinee(); // Lance la génération automatique au démarrage
    }

    void GénérerTextureCombinee()
    {
        int tailleCase = textureDamier.width / nombreCases; // Taille d'une case
        textureCombinee = new Texture2D(textureDamier.width, textureDamier.height);

        // Parcourt chaque pixel de la texture
        for (int y = 0; y < textureCombinee.height; y++)
        {
            for (int x = 0; x < textureCombinee.width; x++)
            {
                Color couleurDamier = textureDamier.GetPixel(x, y); // Récupère la couleur du damier à cet endroit

                if (couleurDamier == Color.black)
                {
                    // Si c'est une case noire, on garde du noir
                    textureCombinee.SetPixel(x, y, Color.black);
                }
                else
                {
                    // Sinon on applique du bruit coloré
                    int bx = x % textureBruit.width; // Position x dans la texture bruit (répétition)
                    int by = y % textureBruit.height; // Position y dans la texture bruit (répétition)

                    Color bruit = textureBruit.GetPixel(bx, by); // Pixel de bruit
                    Color bruitColoré = couleurClair * bruit.grayscale; // On teinte le bruit avec la couleur claire
                    textureCombinee.SetPixel(x, y, bruitColoré);
                }
            }
        }

        textureCombinee.Apply(); // Applique tous les changements sur la texture finale

        // Affecte la texture générée au matériel du GameObject
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.mainTexture = textureCombinee;
        }
    }
}
