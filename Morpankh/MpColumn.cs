namespace Morpankh;

public record MpColumn<TItem>(string Title, Func<TItem, object?> Value);
