<template>
  <div>
    <h1>Vulnerable E-Commerce</h1>
    <nav>
      <router-link to="/">Products</router-link> |
      <router-link to="/login">Login</router-link> |
      <router-link to="/register">Register</router-link> |
      <router-link to="/order">Order</router-link>
    </nav>
    <router-view />
  </div>
</template>
<script>
export default {};
</script>
