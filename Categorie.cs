using System;

public class Categorie
{
    private static int compteurId = 1; // Compteur statique pour les IDs auto-incrémentés

    public int Id { get; private set; }
    public string Libelle { get; set; }

    public Categorie(string libelle)
    {
        Id = compteurId++;
        Libelle = libelle;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Libelle: {Libelle}";
    }
}