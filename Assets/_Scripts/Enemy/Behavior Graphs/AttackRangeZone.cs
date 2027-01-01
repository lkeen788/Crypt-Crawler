using System;
using Unity.Behavior;

[BlackboardEnum]
public enum AttackRangeZone
{
	OutOfRange,
	InLongDistanceAttackRangeFar,
	InLongDistanceAttackRangeClose,
	CloserThanMinAttackRange
}
