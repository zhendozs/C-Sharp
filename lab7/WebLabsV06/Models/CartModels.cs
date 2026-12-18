namespace WebLabsV06.Models;

public record CartLine(Book Book, int Count);
public record CartInfo(decimal Total, int Count);
