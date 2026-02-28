import ProductDetails from '@/pageComponents/ProductDetails/ProductDetails';

export default async function ProductPage({
  params,
}: {
  params: Promise<{ productId: string }>;
}) {
  const { productId } = await params;

  return <ProductDetails productId={productId} />;
}
