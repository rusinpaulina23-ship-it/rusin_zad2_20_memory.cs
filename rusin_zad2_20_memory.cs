using System;
using System.Collections.Generic;

class Card
{
    public int Value;
    public bool Open;
    public bool Matched;

    public Card(int v)
    {
        Value = v;
        Open = false;
        Matched = false;
    }
}

class Deck
{
    public List<Card> Cards = new List<Card>();

    public Deck()
    {
        List<int> values = new List<int>() { 1, 1, 2, 2 };
        Random r = new Random();
        for (int i = values.Count - 1; i > 0; i--)
        {
            int j = r.Next(i + 1);
            int temp = values[i];
            values[i] = values[j];
            values[j] = temp;
        }
        foreach (int v in values)
            Cards.Add(new Card(v));
    }
}

class Game
{
    public Deck Deck = new Deck();
    public int Moves = 0;
    DateTime start = DateTime.Now;

    public void Flip(int i)
    {
        Deck.Cards[i].Open = true;
    }

    public bool Check(int a, int b)
    {
        Moves++;
        var c1 = Deck.Cards[a];
        var c2 = Deck.Cards[b];
        if (c1.Value == c2.Value)
        {
            c1.Matched = true;
            c2.Matched = true;
            return true;
        }
        else
        {
            c1.Open = false;
            c2.Open = false;
            return false;
        }
    }

    public double Time()
    {
        return (DateTime.Now - start).TotalSeconds;
    }
}

class Program
{
    static void Main()
    {
        Game game = new Game();
        game.Flip(0);
        game.Flip(1);

        if (game.Check(0, 1))
            Console.WriteLine("Para");
        else
            Console.WriteLine("Nie para");

        Console.WriteLine("Ruchy: " + game.Moves);
        Console.WriteLine("Czas: " + game.Time() + " s");
    }
}
