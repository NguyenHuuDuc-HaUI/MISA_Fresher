<template>
  <div class="header-main d-flex align-items-center justify-content-between">
     <!-- HeaderLeftMain gồm các tiêu đề và nút trở về -->
    <div class="header-left d-flex align-items-center">
      <button v-if="showBack" class="back-btn" @click="$emit('back')" title="Trở về">
        <i class="icon icon-arrow-left"></i>
      </button>
      <h1 class="title" :title="title">{{ title }}</h1>
    </div>
    <!-- HeaderAction gồm các button thao tác -->
    <div class="header-actions d-flex align-items-center">
      <MsButton
        v-for="btn in actions"
        :key="btn.key || btn.label"
        :class="btn.curClass || 'btn-white'"
        :disabled="btn.disabled"
        @click="$emit('action', btn)"
      >
        <i v-if="btn.icon" class="icon" :class="btn.icon" />
        {{ btn.label }}
      </MsButton>

      <MsButtonSplit
        v-if="split"
        :label="split.label || ''"
        :curClass="split.curClass || 'btn-success'"
        :items="split.items || []"
        :disabled="split.disabled"
        :primaryToggles="!!split.primaryToggles"
        :hideToggle="!!split.hideToggle"
        @primary-click="$emit('split-click')"
        @select="$emit('split-select', $event)"
      >
        <i v-if="split.icon" class="icon" :class="split.icon" />
        {{ split.label || '' }}
      </MsButtonSplit>
    </div>
  </div>
</template>

<script setup>
import MsButton from '@/components/bases/ms-button/MsButton.vue'
import MsButtonSplit from '@/components/bases/ms-button/MsButtonSplit.vue'

const props = defineProps({
  title: { type: String, default: '' },
  // Back button is optional; default hidden
  showBack: { type: Boolean, default: false },
  actions: { type: Array, default: () => [] },
  split: { type: Object, default: null },
})

defineEmits(['back', 'action', 'split-click', 'split-select'])
</script>

<style scoped>
.header-main {
  padding-bottom: 16px;
}
.title {
  font-size: 20px;
  font-weight: 700;
  color: #1f1f1f;
}
.header-left {
  gap: 12px;
}

.back-btn {
  width: 36px;
  height: 36px;
  border: none;
  color: #1f1f1f;
  display: inline-flex;
  align-items: center;
  justify-content: center;
}
.back-btn:hover {
  background-color: #AFB3C1;
  opacity: 0.5;
  border-radius: 50%;
  cursor: pointer;
}
.header-actions {
  gap: 8px;
}
</style>
