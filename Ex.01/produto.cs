using System;
using System.Text;
class Produto
{
    private string nome;
    public string Nome
    {
        get {
             return nome; 
             }
        set {
            if (value.Length > 1)
                nome = value;
            else
            throw new Exception("O nome deve conter mais de um caracter");
             }
    }
        public double Preco {get; set;}
        public int Estoque {get; private set;}

        public Produto()
        {
            this.Estoque = 0;
        }

        public Produto(string nome, double preco)
        {
            this.Nome = nome;
            this.Preco = preco;
            this.Estoque = 0;
        }
        public int Vender(int quantidade)
        {
            if (this.Estoque - quantidade >= 0)
                this.Estoque -= quantidade;
                return this.Estoque;   
        }
        public int Comprar(int quantidade)
        {
            this.Estoque += quantidade;
            return this.Estoque;
        }

        public string ObterTexto()
        {
                StringBuilder sb = new StringBuilder();
                sb.Append($"\nNome: {this.Nome}\n");
                sb.Append($"\nPreço: {this.Preco:F2}\n");
                sb.Append($"\nEstoque: {this.Estoque}\n");  
                return sb.ToString();
    }
    }

