namespace tabuleiro;

public class Tabuleiro
{
    public int linhas { get; set; }
    public int colunas { get; set; }
    // so o tabuleiro pode alterar as peças (a matriz de peças abaixo)
    private Peca[,] pecas;

    public Tabuleiro(int linhas, int colunas)
    {
        this.linhas = linhas;
        this.colunas = colunas;
        pecas = new Peca[linhas, colunas];
    }

    public Peca peca(int linha, int coluna)
    {
        return pecas[linha, coluna];
    }

    public void ColocarPeca(Peca p, Posicao pos)
    {
        pecas[pos.linha, pos.coluna] = p;
        p.posicao = pos;
    }
}