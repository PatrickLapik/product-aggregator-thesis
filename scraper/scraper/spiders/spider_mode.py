from __future__ import annotations

from enum import Enum


class SpiderMode(str, Enum):
    PRICE_UPDATE = "price-update"
    PRODUCT_UPDATE = "product-update"

    @classmethod
    def parse(cls, raw: str | None) -> "SpiderMode":
        if raw is None:
            raise ValueError(
                "Please provide a mode via '-a mode=<value>'. "
                f"Valid modes include: {', '.join(m.value for m in cls)}."
            )

        normalized = raw.strip().lower()
        for mode in cls:
            if normalized == mode.value:
                return mode

        raise ValueError(
            f"Invalid spider arg mode: {raw!r}. "
            f"Valid modes include: {', '.join(m.value for m in cls)}."
        )
