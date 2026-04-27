using SellHelper.Domain.Enums;

namespace SellHelper.Application.Interfaces;

public interface ICommentIntentClassifier
{
    CommentIntent Classify(string text);
}
