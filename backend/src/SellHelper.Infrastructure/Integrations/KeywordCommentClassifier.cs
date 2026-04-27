using SellHelper.Application.Interfaces;
using SellHelper.Domain.Enums;

namespace SellHelper.Infrastructure.Integrations;

public class KeywordCommentClassifier : ICommentIntentClassifier
{
    private static readonly string[] PriceWords = { "price", "cost", "how much", "السعر", "كم", "بكم" };
    private static readonly string[] BuyWords = { "i want", "buy", "order", "send me", "اريد", "ابغى", "اطلب" };
    private static readonly string[] ComplaintWords = { "broken", "refund", "bad", "horrible", "مشكلة", "ارجاع" };
    private static readonly string[] PraiseWords = { "love", "great", "amazing", "ممتاز", "رائع" };

    public CommentIntent Classify(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return CommentIntent.Unknown;
        var lower = text.ToLowerInvariant();
        if (BuyWords.Any(w => lower.Contains(w))) return CommentIntent.PurchaseIntent;
        if (PriceWords.Any(w => lower.Contains(w))) return CommentIntent.PriceInquiry;
        if (ComplaintWords.Any(w => lower.Contains(w))) return CommentIntent.Complaint;
        if (PraiseWords.Any(w => lower.Contains(w))) return CommentIntent.Praise;
        if (lower.Contains('?') || lower.Contains('؟')) return CommentIntent.Question;
        return CommentIntent.Unknown;
    }
}
