namespace BingoPlus.Domain.Entities;

public enum UserRole
{
    Player,
    Agent,
    Admin
}

public enum GameStatus
{
    WAITING,
    CALLED,
    CLAIMED,
    VERIFIED,
    PAID,
    CANCELLED
}

public enum TransactionType
{
    DEPOSIT,
    WITHDRAWAL,
    WIN,
    REFUND,
    BONUS,
    ENTRY_FEE
}

public enum TransactionStatus
{
    PENDING,
    APPROVED,
    REJECTED,
    COMPLETED
}

public enum ClaimStatus
{
    PENDING,
    APPROVED,
    REJECTED
}
