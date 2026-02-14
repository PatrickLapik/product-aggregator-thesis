'use client';

import * as React from 'react';
import {
  usePathname,
  useRouter,
  useSearchParams as useNextSearchParams,
} from 'next/navigation';

type SearchParams = Record<string, string | number | boolean>;

export function useSearchParams<T extends SearchParams>(options: {
  defaultValues: T;
}): [T, (updates: Partial<T>) => void] {
  const pathname = usePathname();
  const router = useRouter();
  const searchParams = useNextSearchParams();

  const parsed = () => {
    const obj = { ...options.defaultValues };

    searchParams?.forEach((value, key) => {
      const typeOfValue = typeof options.defaultValues[key as keyof T];

      if (!value) return;

      switch (typeOfValue) {
        case 'number':
          obj[key as keyof T] = parseInt(value) as T[keyof T];
          break;
        case 'boolean':
          obj[key as keyof T] = (value === 'true') as T[keyof T];
          break;
        default:
          obj[key as keyof T] = value as T[keyof T];
      }
    });

    return obj;
  };

  const set = (updates: Partial<T>) => {
    const params = new URLSearchParams(searchParams?.toString());

    for (const [key, value] of Object.entries(updates)) {
      if (value === undefined || value === null) {
        params.delete(key);
      } else {
        params.set(key, String(value));
      }
    }

    router.replace(`${pathname}?${params.toString()}`);
  };

  return [parsed(), set];
}
