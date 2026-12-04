<template>
  <div class="container">
    <h1 class="text-center">Корзина</h1>

    <Alert v-if="success" v-model="success" class="alert-success" />
    <Alert v-if="error" v-model="error" class="alert-danger" />

    <CartTable />

    <div class="d-flex justify-content-between align-items-center mt-3">
      <span class="fs-5">Итого: <strong>${{ $store.getters.cartTotal }}</strong></span>
      <button
        class="btn btn-primary"
        :disabled="!$store.getters.numberOfItemsInCart || saving"
        @click="saveOrder"
      >
        {{ saving ? 'Сохранение...' : 'Сохранить заказ' }}
      </button>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue'
import CartTable from '@/components/cart/CartTable.vue';
import Alert from '@/components/misc/Alert.vue';

export default defineComponent({
  name: 'Cart',
  components: {
    CartTable,
    Alert
  },
  data() {
    return {
      saving: false,
      success: '',
      error: ''
    }
  },
  methods: {
    saveOrder() {
      this.saving = true;
      this.success = '';
      this.error = '';

      this.$store.dispatch('saveOrder')
        .then((order: any) => {
          this.success = `Заказ №${order.id} сохранён`;
        })
        .catch(() => {
          this.error = 'Не удалось сохранить заказ';
        })
        .finally(() => {
          this.saving = false;
        });
    }
  }
})
</script>
