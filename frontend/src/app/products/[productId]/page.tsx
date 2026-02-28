import ProductDetails from '@/pageComponents/ProductDetails/ProductDetails';

export async function generateStaticParams() {
  return [{ productId: 'tuss' }];
}

export default function ProductPage() {
  return <ProductDetails />;
}
