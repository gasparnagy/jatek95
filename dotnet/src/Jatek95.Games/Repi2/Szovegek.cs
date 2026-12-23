using Jatek95.Dos;

namespace Jatek95.Games.Repi2;

/// <summary>The writings inside the level (TESZT.KEP), in English.</summary>
public static class Szovegek
{
    public const int OszlopMeret = 21; // array[1..21] of char

    // A translation takes the place of the original, so the level stays the same. REPI.CHR has
    // Ő in the place of Æ and Ó in the place of æ.
    static readonly Text[] Feliratok =
    [
        new("...mindenki másképp csinálja...", "...we each do it differently..."),
        new("...hát akkor...", "...well then..."),
        new("...embertelen...", "...inhuman..."),
        new("...madarak jönnek...", "...birds coming..."),
        new("AJÁNLOM E JÁTÉKOT MINDAZOKNAK AKIKNEK NINCS JOBB DOLGUK EZENKÍVÜL neked !",
            "DEDICATED TO ALL WHO HAVE NOTHING BETTER TO DO THAN THIS and to you !"),
        new("...gyerünk BOX...", "...come on BOX..."),
        new("...mindíg az élet napos oldalát nézd...", "always look on the bright side of life."),
        new("...biztonsági öveket kérjük bekapcsolni...", "...please fasten your seat belts..."),
        new("ÜDVÖZLET TÆLEM (gáspár)", "HELLO FROM ME (gáspár)"),
        new("MINDJÁRT JÖN VALAMI", "SOMETHING IS COMING"),
        new("mindenki tudja hogy ennyi az egész...", "everybody knows that this is all..."),
        new("az ÉLET csak arasznyi repülés földtől a földig...", "LIFE is just a span of flight from earth to earth"),
        new("a VILÁGnak mindegy, hogy meddig élsz,", "the WORLD cares not how long you live"),
        new("de NEKED és NEKEM ez most az egyetlen,", "but for YOU and ME this is the only,"),
        new("az ELSÆ, s az UTOLSæ BEVETÉS !", "the FIRST and the LAST MISSION"),
        new("messze még a FÖLD,", "EARTH is far ahead"),
        new("messze már az ÉG !", "SKY is far behind!"),
        new("GRATULÁLUNK ÖN NYERT !!!", "CONGRATULATIONS YOU WON!"),
        new("EZ A FAL CSAK", "THIS WALL IS "),
        new("FAL   ", "A WALL"),
    ];

    /// <summary>The level with its writings in English.</summary>
    public static byte[] Angolul(byte[] palya) => PalyaSzoveg.Csere(palya, OszlopMeret, elsoSor: 0, Feliratok);
}
