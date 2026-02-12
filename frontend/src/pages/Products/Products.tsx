import ProductCard from '@/components/ProductCard/ProductCard';
import Block from '@/components/ui/Block/Block';
import ItemGrid from '@/components/ui/ItemGrid/ItemGrid';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';

const Products: React.FunctionComponent = () => {
  return (
    <Block>
      <Well>
        <h4>Tooted</h4>
        <Separator />
        <ItemGrid>
            
<ProductCard
  imageUrl="/products/milk.jpg"
  name="Alma Piim 2.5%"
  weight="1.5L"
  price={1.99}
  oldPrice={2.49}
  unitPrice="€1.59/L"
  label="Soodsaim valik"
  vendorName="Rimi"
/>
        </ItemGrid>
      </Well>
    </Block>
  );
};

export default Products;
