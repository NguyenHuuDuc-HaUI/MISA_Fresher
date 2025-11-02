<template>
  <header class="header d-flex align-items-center justify-content-between">
    <div class="header-left d-flex align-items-center">
      <i class="icon icon-head"></i>
      <img src="@/components/icons/icon-logo.svg" alt="Logo" class="header-logo" />
      <span class="text-header">Tiền lương</span>
      <div class="searchInfo d-flex align-items-center">
        <i class="icon icon-search"></i>
        <MsInput
          id="searchInfo"
          placeholder="Tìm kiếm"
          class="search-header"
        />
      </div>
    </div>
    <div class="header-right d-flex align-items-center">
        <div class="icon-title d-flex align-items-center">
            <i class="icon icon-speaker"></i>
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <img src="@/components/icons/cs-icon-store.svg" alt="">
            <span class="new-noti">2</span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <img src="@/components/icons/icon-chat.svg" alt="">
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <i class="icon icon-notification"></i>
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <i class="icon icon-question"></i>
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <i class="icon icon-dotcircle"></i>
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <img src="@/components/icons/icon-ligh.svg" alt="">
            <span class="new-noti"></span>
        </div>
        <div class="icon-title d-flex align-items-center">
            <img src="@/assets/images/logo.svg" alt="avatar" class="header-avatar" />
            <span class="new-noti">3</span>
        </div>
    </div>
  </header>
</template>
<script setup>
import MsInput from '../bases/ms-input/MsInput.vue'
</script>
<style scoped>
.header {
  height: 56px;
  padding: 0 20px;
  border-bottom: 1px solid #E0E0E0;
  background-color: #F6F6F6;
}
.header-left {
  gap: 18px;
  margin: 8px 0;
}
.text-header {
  font-size: 20px;
  font-weight: bold;
}
.searchInfo {
    position: relative;
}
.searchInfo .icon-search {
    position: absolute;
    pointer-events: none;
    margin-left: 8px;
    opacity: 0.7;
}
.searchInfo .search-header {
    padding-left: 32px;
    width: 300px;
    height: 32px;
    background-color: rgb(240, 239, 239);
}
.header-right {
  gap: 20px;
  margin-right: 8px 0;
}
.icon-title {
  position: relative;
}
.new-noti {
  position: absolute;
  top: 0;
  right: 0;
  transform: translate(50%, -50%);
  background-color: #e53935; /* red background */
  color: #fff; /* white text */
  border-radius: 999px;
  min-width: 16px;
  height: 16px;
  padding: 0 4px;
  font-size: 10px;
  line-height: 16px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-weight: 600;
  border: 2px solid #FFFFFF; /* subtle ring to separate from icon */
  pointer-events: none; /* purely decorative */
}
.new-noti:empty {
  display: none; /* hide when there's no text */
}
.header-avatar {
    display: inline-block;
    width: 36px;
    height: 36px;
    border-radius: 50%;
    font-size: 14px;
    font-weight: bold;
    color: #FFFFFF;
    text-align: center;
    line-height: 28px;
    margin-right: 6px;
    vertical-align: middle;
}
</style>
