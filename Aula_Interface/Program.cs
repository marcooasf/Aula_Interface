using Aula_Interface.ListaInterface;
using Aula_Interface.ListaInterface.Ex02;
using Aula_Interface.ListaInterface.Ex03;
using Aula_Interface.ListaInterface.Ex04;
using Aula_Interface.ListaInterface.Ex05;
using Aula_Interface.ListaInterface.Ex06;
using Aula_Interface.ListaInterface.Ex07;
using Aula_Interface.ListaInterface.Ex08;
using Aula_Interface.ListaInterface.Ex09;

namespace Aula_Interface;

class Program
{
    static void Main(string[] args)
    {
        //Ex01();
        //Ex02();
        //Ex03();
        //Ex04();
        //Ex05();
        //Ex06();
        //Ex07();
        //Ex08();
        Ex09();
    }

    static void Ex01()
    {
        Cachorro cao1 = new Cachorro();
        Gato gato1 = new Gato();
        Passaro passaro1 = new Passaro();
        
        cao1.Falar();
        cao1.Mover(15);
        
        gato1.Falar();
        gato1.Mover(25);
        
        passaro1.Falar();
        passaro1.Mover(100);
    }

    static void Ex02()
    {
        Circulo c1 = new Circulo();
        c1.Raio = 5;
        Console.WriteLine($"Área do círculo: {c1.CalcularArea()}");
        Console.WriteLine($"Perímetro do círculo: {c1.CalcularPerimetro()}");
        
        Retangulo r1 = new Retangulo();
        r1.Largura = 15;
        r1.Altura = 10;
        Console.WriteLine($"Área do retângulo: {r1.CalcularArea()}");
        Console.WriteLine($"Perímetro do retângulo: {r1.CalcularPerimetro()}");
        
        Triangulo t1 = new Triangulo();
        t1.Largura = 15;
        t1.Altura = 10;
        Console.WriteLine($"Área do triângulo: {t1.CalcularArea()}");
        Console.WriteLine($"Perímetro do triângulo: {t1.CalcularPerimetro()}");
    }

    static void Ex03()
    {
        PlayerMP3 mp3 = new PlayerMP3();
        PlayerVideo video = new PlayerVideo();
        PlayerStreaming streaming = new PlayerStreaming();
        
        mp3.Play();
        mp3.Pause();
        mp3.Stop();
        mp3.Avancar(30);
        
        video.Play();
        video.Pause();
        video.Stop();
        video.Avancar(45);
        
        streaming.Play();
        streaming.Pause();
        streaming.Stop();
        streaming.Avancar(60);
        
        
    }

    static void Ex04()
    {
        ProcessadorBoleto boleto = new ProcessadorBoleto();
        ProcessadorCartaoCredito cartaoCredito = new ProcessadorCartaoCredito();
        ProcessadorPayPal payPal = new ProcessadorPayPal();
        
        boleto.ProcessarPagamento(100.90m);
        cartaoCredito.ProcessarPagamento(975);
        payPal.ProcessarPagamento(250.50m);
        
        boleto.CancelarPagamento();
        cartaoCredito.CancelarPagamento();
        payPal.CancelarPagamento();
    }

    static void Ex05()
    {
        Carro carro1 = new Carro();
        Aviao aviao1 = new Aviao();
        Trem trem1 = new Trem();
        
        carro1.IniciarViagem("São Paulo");
        carro1.FinalizarViagem();
        
        aviao1.IniciarViagem("Rio de Janeiro");
        aviao1.FinalizarViagem();
        
        trem1.IniciarViagem("Brasília");
        trem1.FinalizarViagem();
    }
    
    static void Ex06()
    {
        List<INotificador> notificadores = new List<INotificador>();
        
        notificadores.Add(new NotificadorEmail());
        notificadores.Add(new NotificadorSMS());
        notificadores.Add(new NotificadorWhatsApp());

        string destinatario = "Pedro Python";
        string mensagem = "Nosso evento de corrida de kart corporativo está chegando!";

        foreach (INotificador notificador in notificadores)
        {
            notificador.EnviarMensagem(destinatario, mensagem);
            Console.WriteLine();
        }
    }

    static void Ex07()
    {
        CarrinhoDeCompras carrinho = new  CarrinhoDeCompras();
        
        ProdutoLivro livro = new ProdutoLivro();
        livro.Titulo = "O Senhor dos Anéis";
        livro.PrecoBase = 49.90m;
        
        ProdutoEletronico eletronico = new ProdutoEletronico();
        eletronico.Nome = "Monitor";
        eletronico.PrecoBase = 1500;
        
        ProdutoMovel movel = new ProdutoMovel();
        movel.Nome = "Cadeira de escritório";
        movel.PrecoBase = 2750;
        
        carrinho.Itens.Add(livro);
        carrinho.Itens.Add(eletronico);
        carrinho.Itens.Add(movel);

        decimal distancia = 50;
        decimal freteTotal = carrinho.CalcularFreteTotal(distancia);

        Console.WriteLine($"Frete total para {distancia} km: R${freteTotal}");
        
        
    }

    static void Ex08()
    {
        List<IAtacar> ataques = new List<IAtacar>();
        
        ataques.Add(new Dragao());
        ataques.Add(new Mago());
        ataques.Add(new Paladino());

        Console.WriteLine("Todos atacam...");
        foreach (IAtacar personagem in ataques)
        {
            personagem.Atacar();
        }
    }

    static void Ex09()
    {
        IFonteDados fonte = new FonteBancoDados();
        IExportador exportador = new ExportadorPDF();
        
        GeradorRelatorio gerador = new GeradorRelatorio(fonte, exportador);
        gerador.Gerar();
    }
}