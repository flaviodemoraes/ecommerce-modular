using System.Reflection;
using System.Xml.Linq;

namespace Ecommerce.Tests;

public class ArquiteturaTests
{
    // Lê os .csproj: pega a referência proibida mesmo que o código ainda não a use.
    [Fact]
    public void Modulo_so_referencia_o_Contracts_de_outro_modulo()
    {
        var pastaModulos = Path.Combine(RaizDaSolution(), "src", "Modules");
        var projetos = Directory.GetFiles(pastaModulos, "*.csproj", SearchOption.AllDirectories);
        Assert.NotEmpty(projetos);

        var violacoes =
            from projeto in projetos
            from referencia in XDocument.Load(projeto).Descendants("ProjectReference")
            let origem = Path.GetFileNameWithoutExtension(projeto)
            let destino = Path.GetFileNameWithoutExtension(referencia.Attribute("Include")!.Value.Replace('\\', '/'))
            where Modulo(origem) != Modulo(destino) && !destino.EndsWith(".Contracts")
            select $"{origem} -> {destino}";

        Assert.Empty(violacoes);
    }

    [Theory]
    [InlineData("Catalogo")]
    [InlineData("Carrinho")]
    [InlineData("Frete")]
    public void Modulo_so_expoe_a_classe_de_registro(string modulo)
    {
        var publicos = Assembly.Load(modulo).GetExportedTypes().Select(t => t.Name);

        Assert.Equal([$"{modulo}Module"], publicos);
    }

    private static string Modulo(string projeto) => projeto.Split('.')[0];

    private static string RaizDaSolution()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "Ecommerce.slnx")))
            pasta = pasta.Parent;
        return pasta?.FullName ?? throw new InvalidOperationException("Ecommerce.slnx não encontrado.");
    }
}
