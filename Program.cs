Console.Clear();

Console.ForegroundColor = ConsoleColor.Blue;

Console.ForegroundColor = ConsoleColor.Green;
const string FraseParaSair = "tchau";

Console.WriteLine("--- Groot Chatbot ---\n");



string pergunta;
do
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.Write("Pergunta: ");
    pergunta = Console.ReadLine()!;

    string resposta = ObtemRespostaGroot(pergunta);

    ExibeResposta(ObtemRespostaGroot(pergunta));

} while (pergunta.Trim().ToLower() != FraseParaSair);


void ExibeResposta(string resposta)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"                          Resposta: {resposta}");
    Console.ResetColor();
}

string ObtemRespostaGroot(string pergunta)
{
    return pergunta.Trim().ToLower() == FraseParaSair ?
        "Eu sou Groot!" :
        "Eu sou Groot.";
}

Console.ResetColor();