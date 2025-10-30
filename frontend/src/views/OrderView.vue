<template>
  <div>
    <h2>Place Order</h2>
    <form @submit.prevent="placeOrder">
      <input v-model.number="userId" placeholder="User ID" /> <!-- IDOR vulnerability -->
      <input v-model.number="productId" placeholder="Product ID" />
      <input v-model.number="quantity" placeholder="Quantity" />
      <input v-model="shippingAddress" placeholder="Shipping Address" />
      <button type="submit">Order</button>
    </form>
    <div v-if="message">{{ message }}</div>
  </div>
</template>
<script>
import { placeOrder } from '../api';
export default {
  data() {
    return { userId: '', productId: '', quantity: 1, shippingAddress: '', message: '' };
  },
  methods: {
    async placeOrder() {
      // No authentication, no validation
      await placeOrder({ userId: this.userId, productId: this.productId, quantity: this.quantity, shippingAddress: this.shippingAddress });
      this.message = 'Order placed (no validation, no authentication)';
    }
  }
};
</script>
