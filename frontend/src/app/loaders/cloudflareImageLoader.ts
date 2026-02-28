const normalizeSrc = (src: string) => {
  return src.startsWith('/') ? src.slice(1) : src;
};

export default function cloudflareLoader({
  src,
  width,
  quality,
}: {
  src: string;
  width: number;
  quality?: number;
}) {
  if (src.toLowerCase().includes('.svg')) {
    return `${src}${src.includes('?') ? '&' : '?'}w=${width}`;
  }

  const transformerURL =
    process.env.NEXT_PUBLIC_CLOUDFLARE_TRANSFORMER_BASE_URL || '';

  if (!transformerURL) return src;

  const params = [`width=${width}`, `quality=${quality || 100}`, `format=auto`];

  const paramsString = params.join(',');
  return `${transformerURL}/cdn-cgi/image/${paramsString}/${normalizeSrc(src)}`;
}
