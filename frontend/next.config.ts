import type { NextConfig } from 'next';

const nextConfig: NextConfig = {
  /* config options here */
  reactCompiler: true,
  reactStrictMode: true,
  images: {
   // loader: 'custom',
   // loaderFile: './src/app/loaders/cloudflareImageLoader.ts',
    remotePatterns: [{ hostname: 'https://r2.odavamalt.ee' }],
    unoptimized: true,
  },
};

export default nextConfig;

import('@opennextjs/cloudflare').then(m => m.initOpenNextCloudflareForDev());
