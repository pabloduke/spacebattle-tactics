using SFML.System;

namespace SpaceBattle.AI;

public abstract record AiAction(Guid ShipId);
public record MoveAction(Guid ShipId, Vector2i Destination) : AiAction(ShipId);
public record AttackAction(Guid ShipId, Guid TargetId, int WeaponIndex) : AiAction(ShipId);
