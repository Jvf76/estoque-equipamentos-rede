namespace EstoqueRede.Domain;

public class RegraNegocioException(string mensagem) : Exception(mensagem) { }

public class NaoEncontradoException(string mensagem) : Exception(mensagem) { }
