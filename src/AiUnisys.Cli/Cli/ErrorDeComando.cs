namespace AiUnisys.Cli;

/// <summary>Un error que para el comando. Su mensaje es el motivo que ve el desarrollador.</summary>
public sealed class ErrorDeComando(string motivo) : Exception(motivo);
