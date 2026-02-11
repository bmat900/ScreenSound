Musica musica1 = new Musica();

musica1.nomeMusica = "Roxane";
musica1.artista = "The Police";
musica1.duracao = 240;
musica1.disponivelPlano = true;

Console.WriteLine($"Nome: {musica1.nomeMusica}");
Console.WriteLine($"Artista: {musica1.artista}");

Musica musica2 = new Musica();
musica2.nomeMusica = "Bohemian Rhapsody";
musica2.artista = "Queen";  
musica2.duracao = 354;
musica2.disponivelPlano = false;

Console.WriteLine($"Nome: {musica2.nomeMusica}");
Console.WriteLine($"Artista: {musica2.artista}");