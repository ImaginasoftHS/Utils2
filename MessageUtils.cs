using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ImaginaSoft.Utils
{
    public static class MessageUtils
    {
        //Login
        public static string LOGIN_PASSW_ERRADA = "Autenticação incorrecta!";

        //Titulos
        public static string TITULO_MOTIVOBAIXA = "Motivo da baixa";
        public static string TITULO_PRODUTO = "Produto";
        public static string TITULO_FAMILIAPRODUTO = "Família de Produto";
        public static string TITULO_PAGAMENTO = "Pagamento";
        public static string TITULO_CUSTO_FIXO = "Custo Fixo";
        public static string TITULO_ENTIDADE = "Entidade";
        public static string TITULO_IVA = "IVA";
        public static string TITULO_CENTROCUSTO = "Centro de Custo";
        public static string TITULO_STOCK = "Stock";
        public static string TITULO_GUIASAIDA = "Guia de Saída";
        public static string TITULO_GUIADEVOLUCAO = "Guia de Devolução";
        public static string TITULO_USER = "Utilizadores";
        public static string TITULO_REQUISICAO = "Requisição";
        public static string TITULO_MOVIMENTO = "Movimento de stock";
        public static string TITULO_BAIXA = "Baixa de stock";
        public static string TITULO_PERFIL = "Perfis";
        public static string TITULO_NOTAENCOMENDA = "Nota de Encomenda";
        public static string CONFIG_REALTORIOS = "Configuração de relatórios";
        public static string TITULO_RESULTADO_CONCURSO = "Resultados concurso";
        public static string TITULO_DOCUMENTOTRANSPORTE = "Guia de Transporte";



        //informação
        public static string INF_OPERACAOFALHOU = "A execução da operação falhou!";
        public static string INF_DADOSINVALIDOS = "Existem dados inválidos!";
        public static string INF_OPERACAOSUCESSO = "A operação foi executada com sucesso!";
        public static string INF_REQUISICAODIFERENTE = "Não pode adicionar registos de requisições diferentes!";
        public static string INF_REGISTOJAADICIONADO = "Este registo já foi adicionado!";
        public static string INF_NAOEXISTESTOCK = "Não existe stock para este produto!";
        public static string INF_ADMINUNICO = "Este é o único utilizador Administrador, pelo que não pode ser eliminado!";
        public static string INF_NAOEXISTEM_DADOS_PARA_GRAVAR = "Não existe dados para guardar!";
        public static string INF_MATERIAL_REQ_UNICA = "O produto(seleccionado ou na requisição) obriga a requisição em separado!";
        public static string INF_FACTURA_ABERTA_NAO_EXISTE = "A Factura que procura não foi encontrada!";
        public static string INF_FACTURA_EXISTE = "Existe um documento com este número. Deseja carregar os respectivos dados?";

        public static string INF_FACTURA_ABERTA = "A Factura fica no estado aberto! Poderá terminá-la mais tarde" + Environment.NewLine
                                                  + "ou continuar a inserir produtos desta factura." + Environment.NewLine
                                                  + "Deseja continuar?";

        public static string INF_FACTURA_FECHADA_NAO_EXISTE = "A Factura já se encontra fechada!";
        public static string INF_QUANTIDADE_A_MAIS = "A quantidade seleccionada é maior que a pedida!";
        public static string INF_QUANTIDADE_ZERO = "A quantidade expedida tem o valor zero (0)!";
        public static string INF_UTILIZADORESCOMPERFIL = "Existem utilizadores com o Perfil seleccionado, pelo que não pode ser eliminado!";
        public static string INF_NAOLIGOUBDNEWSOFT = "Impossível ligar à Base de Dados do Newsoft!";
        public static string INF_ELIMINACAO_ENTIDADE = "Não é permitido eliminar entidades dessa categoria!";
        public static string INF_PRODUTONAOPODESERELIMINADO = "Não pode eliminar este produto, porque já foi utilizado nos movimentos de stock ou foi pedido numa requisição!";
        public static string INF_NOTAENCOMENDA_FOENECEDORDIF = "A Nota de Encomenda tem um fornecedor diferente!";
        public static string INF_FICHEIRO_NAO_EXISTE = "O ficheiro não existe!";

        //pergunta
        public static string PERG_DESEJAELIMINAR = "Deseja eliminar o registo?";
        public static string PERG_DESEJAANULAR = "Deseja anular as alterações efetuadas?";
        public static string PERG_DESEJAIMPRIMIRGUIASAIDA = "Deseja fazer a impressão da Guia de Saída?";
        public static string PERG_DESEJAIMPRIMIRGUIADEVOLUCAO = "Deseja fazer a impressão da Guia de Devolução?";
        public static string PERG_DESEJAIMPRIMIRREQUISICAO = "Deseja fazer a impressão da Requisição?";

        public static string PERG_DESEJATERMINARREQUISICAO = "Quando se terminada uma requisição, esta fica imediatamente" + Environment.NewLine
                                                             + "disponível para o gestor de armazém." + Environment.NewLine 
                                                             + "Deseja terminar a Requisição?";

        public static string PERG_DESEJAGRAVARTEMPORARIAMENTEREQUISICAO = "A requisição fica no estado aberto! Poderá terminá-la mais tarde" + Environment.NewLine
                                                                          + "ou continuar a inserir produtos." + Environment.NewLine
                                                                          + "Deseja continuar?";
        public static string PERG_DESEJAANULARLINHAREQUISICAO = "Deseja anular a linha da requisição?";

        public static string PERG_DESEJAANULARLINHANOTAENC = "Deseja anular a linha da nota de encomenda?";

        public static string PERG_DESEJATERMINARFACTURA = "Quando se termina uma fatura, todos os produtos ficam imediatamente disponíveis em stock." + Environment.NewLine
                                                          + " Não é possível inserir mais produtos referentes à fatura em questão. " + Environment.NewLine
                                                          + " Deseja terminar a Factura?";

        public static string PERG_DADOSNAOGRAVADOS = "Existem dados que ainda não foram gravados. Deseja gravá-los antes de sair?";
        public static string PERG_DESEJAGRAVAR = "Deseja guardar as alterações?";
        public static string PERG_DESEJAELIMINARCOMPONENTES = "Este produto é composto e tem componentes associados. Desejar eliminar o produto mesmo assim?";


        public static string PERG_DESEJAIMPRIMIRNOTAENCOMENDA = "Deseja fazer a impressão da Nota de Encomenda?";

        public static string PERG_DESEJATERMINARNOTAENCOMENDA = "Quando se terminada uma Nota de Encomenda, esta fica imediatamente" + Environment.NewLine
                                                             + "disponível para o gestor de armazém." + Environment.NewLine
                                                             + "Deseja terminar a Nota de Encomenda?";

        public static string PERG_DESEJAGRAVARTEMPORARIAMENTENOTAENCOMENDA = "A Nota de Encomenda fica no estado aberto! Poderá terminá-la mais tarde" + Environment.NewLine
                                                                          + "ou continuar a inserir produtos." + Environment.NewLine
                                                                          + "Deseja continuar?";


        public static string PERG_DESEJAIMPRIMIRDOCUMENTOTRANSPORTE = "Deseja fazer a impressão do documento de transporte?";

        public static string PERG_DESEJATERMINARDOCUMENTOTRANSPORTE = "Deseja terminar o documento de transporte?";

        public static string PERG_DESEJAREALIZAACERTO = "Tem a certeza que quer realizar o acerto de stock?";

        public static string PERG_BKPBDFALHOU = "O backup da base de dados antes da alteração falhou!" + Environment.NewLine + "Deseja continuar sem fazer o backup da base de dados?";





        //Utilizadores
        public static string USER_CONFIRMAPWD = "As passwords não coincidem!";

        //Genérico
        public static string GEN_ELIMINAR = "Eliminar";


        //Erro
        public static string ERR_MOTIVO_OBRIGATORIO = "Motivo obrigatório!";
    }
}
